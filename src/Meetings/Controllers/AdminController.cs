using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

/// <summary>
/// Админка: сообщества, статьи «Культуры», факты дня, теги и роли пользователей.
/// Доступна только роли Admin.
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class AdminController : Controller
{
    private const string DefaultCommunityCover = "/images/covers/c1.svg";
    private const string DefaultArticleCover = "/images/culture/a1.svg";
    private readonly IStatsRepository _stats;
    private readonly ICommunityRepository _communities;
    private readonly ICultureRepository _culture;
    private readonly IDailyFactRepository _facts;
    private readonly ITagRepository _tags;
    private readonly IUserRepository _users;
    private readonly IImageUploadService _uploads;
    private readonly IPasswordService _passwords;
    private readonly IMeetingRepository _meetings;
    private readonly IPostRepository _posts;
    private readonly IMemoryRepository _memories;
    private readonly IReportRepository _reports;

    public AdminController(IStatsRepository stats, ICommunityRepository communities, ICultureRepository culture,
        IDailyFactRepository facts, ITagRepository tags, IUserRepository users, IImageUploadService uploads, IPasswordService passwords,
        IMeetingRepository meetings, IPostRepository posts, IMemoryRepository memories, IReportRepository reports)
    {
        _stats = stats; _communities = communities; _culture = culture; _facts = facts;
        _tags = tags; _users = users; _uploads = uploads; _passwords = passwords;
        _meetings = meetings; _posts = posts; _memories = memories; _reports = reports;
    }

    // ---------- Модерация: жалобы ----------

    public async Task<IActionResult> Reports(bool all = false)
    {
        var list = await _reports.ListAsync(!all);
        foreach (var r in list) await DescribeTargetAsync(r);
        return View(new AdminReportsViewModel { Reports = list, OpenOnly = !all });
    }

    /// <summary>Название цели жалобы и её состояние: есть ли она ещё и скрыта ли.</summary>
    private async Task DescribeTargetAsync(Report r)
    {
        switch (r.TargetType)
        {
            case ReportTargets.Meeting:
                var m = await _meetings.GetAnyByIdAsync(r.TargetId);
                (r.TargetExists, r.TargetTitle, r.TargetHidden) = (m is not null, m?.Title, m?.IsHidden ?? false); break;
            case ReportTargets.Post:
                var p = await _posts.GetAnyByIdAsync(r.TargetId);
                (r.TargetExists, r.TargetTitle, r.TargetHidden) = (p is not null, p?.Title, p?.IsHidden ?? false); break;
            case ReportTargets.Review:
                var v = await _memories.ReviewByIdAsync(r.TargetId);
                (r.TargetExists, r.TargetTitle, r.TargetHidden) = (v is not null, v is null ? null : $"{v.Username} о «{v.MeetingTitle}»: {v.Text}", v?.IsHidden ?? false); break;
            case ReportTargets.Photo:
                var ph = await _memories.PhotoByIdAsync(r.TargetId);
                (r.TargetExists, r.TargetTitle, r.TargetHidden) = (ph is not null, ph is null ? null : $"Фото {ph.Username} со встречи «{ph.MeetingTitle}»", ph?.IsHidden ?? false); break;
        }
    }

    /// <summary>Решение по жалобе: hide — скрыть, show — вернуть, delete — удалить, dismiss — отклонить жалобу.</summary>
    [HttpPost]
    public async Task<IActionResult> ResolveReport(int id, string decision)
    {
        var report = await _reports.GetByIdAsync(id);
        if (report is null) return NotFound();
        if (decision == "dismiss")
        {
            await _reports.CloseAsync(id, ReportStatus.Dismissed);
            TempData["Ok"] = "Жалоба отклонена.";
            return RedirectToAction(nameof(Reports));
        }
        if (decision is not ("hide" or "show" or "delete")) return BadRequest();
        await ModerateAsync(report.TargetType, report.TargetId, decision);
        await _reports.CloseAsync(id, ReportStatus.Resolved);
        return RedirectToAction(nameof(Reports));
    }

    private async Task ModerateAsync(string type, int targetId, string decision)
    {
        var hide = decision == "hide";
        switch (type, decision)
        {
            case (ReportTargets.Meeting, "delete"): await _meetings.AdminDeleteAsync(targetId); break;
            case (ReportTargets.Meeting, _): await _meetings.SetHiddenAsync(targetId, hide); break;
            case (ReportTargets.Post, "delete"): await _posts.AdminDeleteAsync(targetId); break;
            case (ReportTargets.Post, _): await _posts.SetHiddenAsync(targetId, hide); break;
            case (ReportTargets.Review, "delete"): await _memories.DeleteReviewAsync(targetId); break;
            case (ReportTargets.Review, _): await _memories.SetReviewHiddenAsync(targetId, hide); break;
            case (ReportTargets.Photo, "delete"):
                var photo = await _memories.PhotoByIdAsync(targetId);
                await _memories.DeletePhotoAsync(targetId);
                if (photo is not null) _uploads.Delete(photo.ImageUrl);
                break;
            case (ReportTargets.Photo, _): await _memories.SetPhotoHiddenAsync(targetId, hide); break;
        }
        TempData["Ok"] = decision switch { "delete" => "Удалено.", "hide" => "Скрыто с сайта.", _ => "Снова видно на сайте." };
    }

    // ---------- Модерация: любые мероприятия и публикации ----------

    public async Task<IActionResult> Moderation(string? q) => View(new AdminMeetingsViewModel
    {
        Meetings = await _meetings.AdminListAsync(q), Posts = await _posts.AdminListAsync(q), Search = q,
    });

    [HttpPost]
    public async Task<IActionResult> Moderate(string type, int id, string decision, string? q)
    {
        if (type is not (ReportTargets.Meeting or ReportTargets.Post) || decision is not ("hide" or "show" or "delete")) return BadRequest();
        if (type == ReportTargets.Meeting && decision == "delete" && await _meetings.GetAnyByIdAsync(id) is Meeting m) _uploads.Delete(m.CoverImageUrl);
        await ModerateAsync(type, id, decision);
        return RedirectToAction(nameof(Moderation), new { q });
    }

    public async Task<IActionResult> Index() => View(new AdminIndexViewModel { Stats = await _stats.GetAsync() });

    // ---------- Сообщества ----------

    public async Task<IActionResult> Communities() => View(await _communities.SearchAsync(null, null, null));

    [HttpGet]
    public IActionResult CreateCommunity() => View("CommunityForm", new CommunityFormViewModel());

    [HttpPost]
    public async Task<IActionResult> CreateCommunity(CommunityFormViewModel model)
    {
        ValidateCommunity(model);
        var cover = await SaveImageAsync(model.Cover, "communities", nameof(model.Cover));
        if (!ModelState.IsValid) { _uploads.Delete(cover); return View("CommunityForm", model); }
        var id = await _communities.CreateAsync(ToCommunity(model, cover ?? DefaultCommunityCover));
        TempData["Ok"] = "Сообщество создано.";
        return RedirectToAction("Details", "Community", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> EditCommunity(int id)
    {
        var c = await _communities.GetByIdAsync(id);
        if (c is null) return NotFound();
        return View("CommunityForm", new CommunityFormViewModel
        {
            Id = c.Id, Name = c.Name, Category = c.Category, Country = c.Country, ShortDescription = c.ShortDescription,
            Description = c.Description, CurrentCoverUrl = c.CoverImageUrl,
        });
    }

    [HttpPost]
    public async Task<IActionResult> EditCommunity(int id, CommunityFormViewModel model)
    {
        var existing = await _communities.GetByIdAsync(id);
        if (existing is null) return NotFound();
        model.Id = id;
        model.CurrentCoverUrl = existing.CoverImageUrl;
        ValidateCommunity(model);
        var cover = await SaveImageAsync(model.Cover, "communities", nameof(model.Cover));
        if (!ModelState.IsValid) { _uploads.Delete(cover); return View("CommunityForm", model); }
        var community = ToCommunity(model, cover ?? existing.CoverImageUrl);
        community.Id = id;
        await _communities.UpdateAsync(community);
        if (cover is not null) _uploads.Delete(existing.CoverImageUrl);
        TempData["Ok"] = "Сообщество сохранено.";
        return RedirectToAction(nameof(Communities));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCommunity(int id)
    {
        var existing = await _communities.GetByIdAsync(id);
        if (existing is null) return NotFound();
        if (await _communities.DeleteAsync(id))
        {
            _uploads.Delete(existing.CoverImageUrl);
            TempData["Ok"] = $"Сообщество «{existing.Name}» удалено.";
        }
        else TempData["Error"] = "У сообщества есть мероприятия. Сначала их должны удалить организаторы.";
        return RedirectToAction(nameof(Communities));
    }

    private void ValidateCommunity(CommunityFormViewModel model)
    {
        if (!Categories.IsValid(model.Category)) ModelState.AddModelError(nameof(model.Category), "Выберите категорию из списка.");
        if (!Countries.IsValid(model.Country)) ModelState.AddModelError(nameof(model.Country), "Выберите страну из списка.");
    }

    private static Community ToCommunity(CommunityFormViewModel f, string cover) => new()
    {
        Name = f.Name.Trim(), Category = f.Category, Country = f.Country, ShortDescription = f.ShortDescription.Trim(),
        Description = f.Description.Trim(), CoverImageUrl = cover,
    };

    // ---------- Статьи «Культуры» ----------

    public async Task<IActionResult> Articles() => View(await _culture.ListAsync(null, null));

    [HttpGet]
    public IActionResult CreateArticle() => View("ArticleForm", new ArticleFormViewModel());

    [HttpPost]
    public async Task<IActionResult> CreateArticle(ArticleFormViewModel model)
    {
        ValidateArticle(model);
        var cover = await SaveImageAsync(model.Cover, "culture", nameof(model.Cover));
        if (!ModelState.IsValid) { _uploads.Delete(cover); return View("ArticleForm", model); }
        var id = await _culture.CreateAsync(ToArticle(model, cover ?? DefaultArticleCover));
        TempData["Ok"] = "Статья опубликована.";
        return RedirectToAction("Details", "Culture", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> EditArticle(int id)
    {
        var a = await _culture.GetByIdAsync(id);
        if (a is null) return NotFound();
        return View("ArticleForm", new ArticleFormViewModel
        {
            Id = a.Id, Title = a.Title, Category = a.Category, Country = a.Country, Content = a.Content, CurrentCoverUrl = a.CoverImageUrl,
        });
    }

    [HttpPost]
    public async Task<IActionResult> EditArticle(int id, ArticleFormViewModel model)
    {
        var existing = await _culture.GetByIdAsync(id);
        if (existing is null) return NotFound();
        model.Id = id;
        model.CurrentCoverUrl = existing.CoverImageUrl;
        ValidateArticle(model);
        var cover = await SaveImageAsync(model.Cover, "culture", nameof(model.Cover));
        if (!ModelState.IsValid) { _uploads.Delete(cover); return View("ArticleForm", model); }
        var article = ToArticle(model, cover ?? existing.CoverImageUrl);
        article.Id = id;
        await _culture.UpdateAsync(article);
        if (cover is not null) _uploads.Delete(existing.CoverImageUrl);
        TempData["Ok"] = "Статья сохранена.";
        return RedirectToAction(nameof(Articles));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteArticle(int id)
    {
        var existing = await _culture.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _culture.DeleteAsync(id);
        _uploads.Delete(existing.CoverImageUrl);
        TempData["Ok"] = "Статья удалена.";
        return RedirectToAction(nameof(Articles));
    }

    private void ValidateArticle(ArticleFormViewModel model)
    {
        if (!Categories.CultureSections.Contains(model.Category)) ModelState.AddModelError(nameof(model.Category), "Выберите рубрику из списка.");
        if (!Countries.IsValid(model.Country)) ModelState.AddModelError(nameof(model.Country), "Выберите страну из списка.");
    }

    private static CultureArticle ToArticle(ArticleFormViewModel f, string cover) => new()
    {
        Title = f.Title.Trim(), Category = f.Category, Country = f.Country, Content = f.Content.Trim(), CoverImageUrl = cover,
    };

    // ---------- Факты дня ----------

    public async Task<IActionResult> Facts() => View(await _facts.ListAsync());

    [HttpGet]
    public IActionResult CreateFact() => View("FactForm", new FactFormViewModel());

    [HttpPost]
    public async Task<IActionResult> CreateFact(FactFormViewModel model)
    {
        var image = await SaveImageAsync(model.Image, "facts", nameof(model.Image));
        if (!ModelState.IsValid) { _uploads.Delete(image); return View("FactForm", model); }
        await _facts.CreateAsync(new DailyFact { Title = model.Title.Trim(), Content = model.Content.Trim(), Category = model.Category.Trim(), ImageUrl = image });
        TempData["Ok"] = "Факт добавлен. Он появится на главной, когда до него дойдёт очередь.";
        return RedirectToAction(nameof(Facts));
    }

    [HttpGet]
    public async Task<IActionResult> EditFact(int id)
    {
        var f = await _facts.GetByIdAsync(id);
        if (f is null) return NotFound();
        return View("FactForm", new FactFormViewModel
        {
            Id = f.Id, Title = f.Title, Content = f.Content, Category = f.Category, CurrentImageUrl = f.ImageUrl,
        });
    }

    [HttpPost]
    public async Task<IActionResult> EditFact(int id, FactFormViewModel model)
    {
        var existing = await _facts.GetByIdAsync(id);
        if (existing is null) return NotFound();
        model.Id = id;
        model.CurrentImageUrl = existing.ImageUrl;
        var image = await SaveImageAsync(model.Image, "facts", nameof(model.Image));
        if (!ModelState.IsValid) { _uploads.Delete(image); return View("FactForm", model); }
        await _facts.UpdateAsync(new DailyFact
        {
            Id = id, Title = model.Title.Trim(), Content = model.Content.Trim(), Category = model.Category.Trim(),
            ImageUrl = image ?? existing.ImageUrl,
        });
        if (image is not null) _uploads.Delete(existing.ImageUrl);
        TempData["Ok"] = "Факт сохранён.";
        return RedirectToAction(nameof(Facts));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteFact(int id)
    {
        var existing = await _facts.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _facts.DeleteAsync(id);
        _uploads.Delete(existing.ImageUrl);
        TempData["Ok"] = "Факт удалён.";
        return RedirectToAction(nameof(Facts));
    }

    // ---------- Теги ----------

    public async Task<IActionResult> Tags() => View(await _tags.AllAsync());

    [HttpPost]
    public async Task<IActionResult> CreateTag(string? name)
    {
        var parsed = Tag.ParseNames(name).FirstOrDefault();
        if (parsed is null) TempData["Error"] = "Тег: от 2 до 30 символов, без знака |.";
        else if (await _tags.CreateAsync(parsed)) TempData["Ok"] = $"Тег «{parsed}» добавлен.";
        else TempData["Error"] = "Такой тег уже есть.";
        return RedirectToAction(nameof(Tags));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteTag(int id)
    {
        await _tags.DeleteAsync(id);
        TempData["Ok"] = "Тег удалён и снят со всех мероприятий.";
        return RedirectToAction(nameof(Tags));
    }

    // ---------- Пользователи ----------

    public async Task<IActionResult> Users(string? q) =>
        View(new AdminUsersViewModel { Users = await _users.ListAsync(q), Search = q });

    /// <summary>Новая роль начинает действовать, когда пользователь войдёт заново.</summary>
    [HttpPost]
    public async Task<IActionResult> SetRole(int id, string role)
    {
        if (!Roles.All.Contains(role)) return BadRequest();
        if (id == User.RequireId()) TempData["Error"] = "Свою роль изменить нельзя: так можно случайно потерять доступ к админке.";
        else
        {
            await _users.SetRoleAsync(id, role);
            TempData["Ok"] = $"Роль изменена на «{Roles.Label(role)}». Она заработает после повторного входа пользователя.";
        }
        return RedirectToAction(nameof(Users));
    }

    /// <summary>Временный пароль для пользователя, который забыл свой и не создал код восстановления.</summary>
    [HttpPost]
    public async Task<IActionResult> ResetPassword(int id)
    {
        var user = (await _users.ListAsync(null)).FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();
        if (id == User.RequireId()) { TempData["Error"] = "Свой пароль меняйте в настройках аккаунта."; return RedirectToAction(nameof(Users)); }
        var temp = RecoveryCodes.Generate();
        await _users.UpdatePasswordAsync(id, _passwords.Hash(temp));
        TempData["TempPassword"] = $"{user.Username}: {temp}";
        return RedirectToAction(nameof(Users));
    }

    private async Task<string?> SaveImageAsync(IFormFile? file, string folder, string field)
    {
        if (file is null || !ModelState.IsValid) return null;
        var result = await _uploads.SaveAsync(file, folder);
        if (result.Url is null) ModelState.AddModelError(field, result.Error!);
        return result.Url;
    }
}
