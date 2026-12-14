using Meetings.Data.Repositories;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IUserRepository _users;
    private readonly IRegistrationRepository _registrations;
    private readonly IImageUploadService _uploads;
    private readonly IAuthService _auth;

    public ProfileController(IUserRepository users, IRegistrationRepository registrations, IImageUploadService uploads, IAuthService auth)
    {
        _users = users; _registrations = registrations; _uploads = uploads; _auth = auth;
    }

    /// <summary>Старый адрес профиля ведёт в личный кабинет.</summary>
    public IActionResult Index() => RedirectToAction("Index", "Cabinet");

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await _users.GetByIdAsync(User.RequireId());
        if (user is null) return NotFound();
        return View(new ProfileEditViewModel { Username = user.Username, Bio = user.Bio, CurrentAvatarUrl = user.AvatarUrl });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ProfileEditViewModel model)
    {
        var id = User.RequireId();
        var user = await _users.GetByIdAsync(id);
        if (user is null) return NotFound();
        model.CurrentAvatarUrl = user.AvatarUrl;

        model.Username = model.Username?.Trim() ?? "";
        if (ModelState.IsValid && await _users.UsernameTakenAsync(model.Username, id))
            ModelState.AddModelError(nameof(model.Username), "Такой username уже занят.");

        var avatar = user.AvatarUrl;
        if (ModelState.IsValid && model.Avatar is not null)
        {
            var result = await _uploads.SaveAsync(model.Avatar, "avatars");
            if (result.Url is null) ModelState.AddModelError(nameof(model.Avatar), result.Error!);
            else { _uploads.Delete(user.AvatarUrl); avatar = result.Url; }
        }
        if (!ModelState.IsValid) return View(model);

        await _users.UpdateProfileAsync(id, model.Username.Trim(), model.Bio?.Trim(), avatar);
        user.Username = model.Username.Trim();
        // Имя хранится в cookie. Флаг «запомнить меня» сохраняем таким, каким он был.
        var persistent = (await HttpContext.AuthenticateAsync()).Properties?.IsPersistent ?? false;
        await _auth.SignInAsync(user, persistent);
        TempData["Ok"] = "Профиль сохранён.";
        return RedirectToAction("Index", "Cabinet");
    }
}
