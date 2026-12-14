using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meetings.Controllers;

public class AccountController : Controller
{
    private const string RestoreKey = "RestoreUserId";
    private const string RecoveryKey = "NewRecoveryCode";
    private readonly IUserRepository _users;
    private readonly IPasswordService _passwords;
    private readonly IAuthService _auth;
    private readonly IPasswordResetRepository _resets;
    private readonly IEmailSender _email;
    private readonly IWebHostEnvironment _env;

    public AccountController(IUserRepository users, IPasswordService passwords, IAuthService auth,
        IPasswordResetRepository resets, IEmailSender email, IWebHostEnvironment env)
    {
        _users = users; _passwords = passwords; _auth = auth; _resets = resets; _email = email; _env = env;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _users.GetByLoginAsync(model.Login.Trim());
        var valid = user is not null && _passwords.Verify(model.Password, user.PasswordHash);
        if (user is null) _passwords.BurnTime(model.Password);
        if (!valid)
        {
            ModelState.AddModelError("", "Неверный логин или пароль.");
            return View(model);
        }

        // Удалённый аккаунт: пароль верный, поэтому предлагаем восстановить, если срок не прошёл.
        if (user!.IsDeleted)
        {
            if (!user.CanRestore)
            {
                ModelState.AddModelError("", "Этот аккаунт удалён, срок восстановления истёк.");
                return View(model);
            }
            TempData[RestoreKey] = user.Id;
            return RedirectToAction(nameof(Restore));
        }

        await _auth.SignInAsync(user, model.RememberMe);
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl);
        return Home(user.Role);
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        model.Username = model.Username?.Trim() ?? "";
        model.Email = model.Email?.Trim() ?? "";
        if (ModelState.IsValid)
        {
            if (await _users.UsernameTakenAsync(model.Username))
                ModelState.AddModelError(nameof(model.Username), "Такой username уже занят.");
            if (await _users.EmailTakenAsync(model.Email))
                ModelState.AddModelError(nameof(model.Email), "Этот email уже зарегистрирован.");
        }
        if (!ModelState.IsValid) return View(model);

        var user = new User
        {
            Username = model.Username.Trim(),
            Email = model.Email.Trim(),
            PasswordHash = _passwords.Hash(model.Password),
            Role = model.AccountType == Roles.Organizer ? Roles.Organizer : Roles.User,
        };
        try { user.Id = await _users.CreateAsync(user); }
        catch (Microsoft.Data.SqlClient.SqlException e) when (e.Number is 2601 or 2627)
        {
            // Тот же логин успели занять между проверкой и записью.
            ModelState.AddModelError("", "Такой username или email уже зарегистрирован.");
            return View(model);
        }
        await _auth.SignInAsync(user, false);
        return Home(user.Role);
    }

    private IActionResult Home(string role) => role == Roles.Admin
        ? RedirectToAction("Index", "Admin")
        : RedirectToAction("Index", "Cabinet");

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        await _auth.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // ---------- Настройки аккаунта: пароль, код восстановления, удаление ----------

    [HttpGet, Authorize]
    public async Task<IActionResult> Settings()
    {
        var user = await _users.GetByIdAsync(User.RequireId());
        if (user is null) { await _auth.SignOutAsync(); return RedirectToAction(nameof(Login)); }
        return View(await BuildSettingsAsync(user));
    }

    private Task<SettingsViewModel> BuildSettingsAsync(Models.User user) => Task.FromResult(new SettingsViewModel
    {
        User = user,
        HasRecoveryCode = !string.IsNullOrEmpty(user.RecoveryHash),
        NewRecoveryCode = TempData[RecoveryKey] as string,
    });

    [HttpPost, Authorize, EnableRateLimiting("auth")]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordViewModel model)
    {
        var user = await _users.GetByIdAsync(User.RequireId());
        if (user is null) return RedirectToAction(nameof(Login));
        if (ModelState.IsValid && !_passwords.Verify(model.CurrentPassword, user.PasswordHash))
            ModelState.AddModelError("Password.CurrentPassword", "Текущий пароль введён неверно.");
        if (ModelState.IsValid && model.NewPassword == model.CurrentPassword)
            ModelState.AddModelError("Password.NewPassword", "Новый пароль совпадает со старым.");
        if (!ModelState.IsValid)
        {
            var vm = await BuildSettingsAsync(user);
            vm.Password = model;
            return View(nameof(Settings), vm);
        }
        await _users.UpdatePasswordAsync(user.Id, _passwords.Hash(model.NewPassword));
        TempData["Ok"] = "Пароль изменён.";
        return RedirectToAction(nameof(Settings));
    }

    /// <summary>Новый код восстановления: показывается один раз, в БД хранится только его хеш.</summary>
    [HttpPost, Authorize]
    public async Task<IActionResult> RecoveryCode()
    {
        var id = User.RequireId();
        var code = RecoveryCodes.Generate();
        await _users.SetRecoveryHashAsync(id, _passwords.Hash(RecoveryCodes.Normalize(code)));
        TempData[RecoveryKey] = code;
        return RedirectToAction(nameof(Settings));
    }

    [HttpPost, Authorize, EnableRateLimiting("auth")]
    public async Task<IActionResult> Delete([Bind(Prefix = "Delete")] DeleteAccountViewModel model)
    {
        var user = await _users.GetByIdAsync(User.RequireId());
        if (user is null) return RedirectToAction(nameof(Login));
        if (ModelState.IsValid && !_passwords.Verify(model.Password, user.PasswordHash))
            ModelState.AddModelError("Delete.Password", "Пароль введён неверно.");
        if (!ModelState.IsValid)
        {
            var vm = await BuildSettingsAsync(user);
            vm.Delete = model;
            return View(nameof(Settings), vm);
        }
        await _users.SoftDeleteAsync(user.Id);
        await _auth.SignOutAsync();
        TempData["Ok"] = $"Аккаунт удалён. В течение {Models.User.RestoreDays} дней его можно восстановить: просто войдите с тем же паролем.";
        return RedirectToAction("Index", "Home");
    }

    // ---------- Восстановление удалённого аккаунта ----------

    [HttpGet]
    public async Task<IActionResult> Restore()
    {
        if (TempData.Peek(RestoreKey) is not int id) return RedirectToAction(nameof(Login));
        var user = await _users.GetAnyByIdAsync(id);
        if (user is null || !user.CanRestore) return RedirectToAction(nameof(Login));
        return View(new RestoreViewModel
        {
            Username = user.Username, DeletedAt = user.DeletedAt!.Value,
            RestoreUntil = user.DeletedAt.Value.AddDays(Models.User.RestoreDays),
        });
    }

    [HttpPost]
    public async Task<IActionResult> Restore(bool confirm)
    {
        if (TempData[RestoreKey] is not int id) return RedirectToAction(nameof(Login));
        var user = await _users.GetAnyByIdAsync(id);
        if (user is null || !user.CanRestore) return RedirectToAction(nameof(Login));
        if (!confirm) { TempData["Ok"] = "Аккаунт остаётся удалённым."; return RedirectToAction("Index", "Home"); }
        await _users.RestoreAsync(user.Id);
        user.IsDeleted = false;
        await _auth.SignInAsync(user, false);
        TempData["Ok"] = "С возвращением! Аккаунт восстановлен.";
        return Home(user.Role);
    }

    // ---------- Забыли пароль: ссылка на почту ----------

    [HttpGet]
    public IActionResult Forgot() => View(new ForgotPasswordViewModel());

    /// <summary>
    /// Письмо со ссылкой на сброс пароля, ссылка действует 1 час. Ответ одинаковый, есть такой email или нет:
    /// так по форме нельзя узнать, кто зарегистрирован. Если SMTP не настроен, письмо сохраняется в App_Data/mail,
    /// а в режиме разработки ссылка показывается на экране, чтобы проверить сброс локально.
    /// </summary>
    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> Forgot(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var email = model.Email.Trim();
        var user = await _users.GetByLoginAsync(email);
        if (user is { IsDeleted: false } && string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            var token = ResetTokens.Generate();
            await _resets.CreateAsync(user.Id, ResetTokens.Hash(token), AppClock.Now.Add(ResetTokens.Lifetime));
            var link = Url.Action(nameof(Reset), "Account", new { uid = user.Id, token }, Request.Scheme)!;
            var html = $@"<p>Здравствуйте, {System.Net.WebUtility.HtmlEncode(user.Username)}!</p>
<p>Кто-то, возможно вы, попросил сбросить пароль на сайте AKARI.</p>
<p><a href=""{System.Net.WebUtility.HtmlEncode(link)}"">Задать новый пароль</a></p>
<p>Ссылка действует один час. Если вы не просили сброс, просто удалите это письмо: пароль не изменится.</p>";
            var result = await _email.SendAsync(user.Email, "AKARI: сброс пароля", html);
            if (!result.Sent && _env.IsDevelopment()) TempData["DevResetLink"] = link;
        }
        else _passwords.BurnTime(email);
        TempData["Ok"] = "Если такой email зарегистрирован, мы отправили на него ссылку для сброса пароля.";
        return RedirectToAction(nameof(Forgot));
    }

    [HttpGet]
    public async Task<IActionResult> Reset(int uid, string? token)
    {
        if (string.IsNullOrEmpty(token) || await _resets.FindValidAsync(uid, ResetTokens.Hash(token)) == 0)
        {
            TempData["Error"] = "Ссылка устарела или уже использована. Запросите новую.";
            return RedirectToAction(nameof(Forgot));
        }
        return View(new ResetPasswordViewModel { UserId = uid, Token = token });
    }

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> Reset(ResetPasswordViewModel model)
    {
        var resetId = await _resets.FindValidAsync(model.UserId, ResetTokens.Hash(model.Token));
        if (resetId == 0)
        {
            TempData["Error"] = "Ссылка устарела или уже использована. Запросите новую.";
            return RedirectToAction(nameof(Forgot));
        }
        if (!ModelState.IsValid) return View(model);
        await _users.UpdatePasswordAsync(model.UserId, _passwords.Hash(model.NewPassword));
        await _resets.UseAsync(resetId, model.UserId);
        TempData["Ok"] = "Пароль изменён. Войдите с новым паролем.";
        return RedirectToAction(nameof(Login));
    }

    // ---------- Забыли пароль: вход по коду восстановления ----------

    [HttpGet]
    public IActionResult Recover() => View(new RecoverViewModel());

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> Recover(RecoverViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _users.GetByLoginAsync(model.Login.Trim());
        var code = RecoveryCodes.Normalize(model.Code);
        var valid = user is { IsDeleted: false, RecoveryHash: not null } && _passwords.Verify(code, user.RecoveryHash!);
        if (user?.RecoveryHash is null) _passwords.BurnTime(code);
        if (!valid)
        {
            ModelState.AddModelError("", "Логин или код восстановления не подходят.");
            return View(model);
        }
        // Код одноразовый: после смены пароля его нужно создать заново.
        await _users.UpdatePasswordAsync(user!.Id, _passwords.Hash(model.NewPassword));
        await _users.SetRecoveryHashAsync(user.Id, null);
        TempData["Ok"] = "Пароль изменён. Войдите с новым паролем и создайте новый код восстановления в настройках.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied() => View("~/Views/Home/Status.cshtml", 403);
}
