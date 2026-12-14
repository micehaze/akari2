using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

/// <summary>Все действия доступны только роли Organizer. Владение проверяется и здесь, и в WHERE репозиториев.</summary>
[Authorize(Roles = Roles.Organizer)]
public class OrganizerController : Controller
{
    private const string DefaultCover = "/images/events/e1.svg";
    private readonly IMeetingRepository _meetings;
    private readonly IPostRepository _posts;
    private readonly IRegistrationRepository _registrations;
    private readonly ICommunityRepository _communities;
    private readonly IImageUploadService _uploads;
    private readonly ITagRepository _tags;

    public OrganizerController(IMeetingRepository meetings, IPostRepository posts, IRegistrationRepository registrations,
        ICommunityRepository communities, IImageUploadService uploads, ITagRepository tags)
    {
        _meetings = meetings; _posts = posts; _registrations = registrations; _communities = communities; _uploads = uploads; _tags = tags;
    }

    private async Task FillEventOptionsAsync(MeetingFormViewModel model)
    {
        model.CommunityOptions = await _communities.OptionsAsync();
        model.TagOptions = await _tags.AllAsync();
    }

    private int Me => User.RequireId();

    public async Task<IActionResult> Index()
    {
        var events = await _meetings.ByOrganizerAsync(Me);
        var posts = await _posts.ByAuthorAsync(Me);
        return View(new DashboardViewModel
        {
            EventCount = events.Count, PostCount = posts.Count,
            ParticipantCount = await _registrations.TotalForOrganizerAsync(Me),
            Events = events.Take(5).ToList(), Posts = posts.Take(5).ToList(),
        });
    }

    public async Task<IActionResult> Events() => View(await _meetings.ByOrganizerAsync(Me));
    public async Task<IActionResult> Posts() => View(await _posts.ByAuthorAsync(Me));

    public async Task<IActionResult> Participants(int id)
    {
        var meeting = await _meetings.GetAnyByIdAsync(id);
        if (meeting is null) return NotFound();
        if (meeting.OrganizerId != Me) return Forbid();
        return View(new ParticipantsViewModel { Meeting = meeting, Participants = await _registrations.ParticipantsAsync(id) });
    }

    /// <summary>
    /// Вход по билету: организатор сканирует QR-код гостя камерой телефона, открывается эта страница.
    /// Код можно ввести и вручную. Отметить можно только гостя своего мероприятия.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CheckIn(string? code)
    {
        var vm = new CheckInViewModel { Code = code };
        if (!string.IsNullOrWhiteSpace(code)) await FindTicketAsync(vm);
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> CheckIn(string? code, bool confirm)
    {
        var vm = new CheckInViewModel { Code = code };
        await FindTicketAsync(vm);
        if (vm.Ticket is not null && confirm)
        {
            await _registrations.SetCheckedInAsync(vm.Ticket.Id, Me, true);
            await FindTicketAsync(vm);
            vm.Success = true;
            vm.Message = $"{vm.Ticket!.Username} отмечен(а): пришёл(ла).";
        }
        return View(vm);
    }

    private async Task FindTicketAsync(CheckInViewModel vm)
    {
        var code = (vm.Code ?? "").Trim().ToUpperInvariant();
        vm.Code = code;
        vm.Ticket = code.Length == 0 ? null : await _registrations.FindTicketAsync(code, Me);
        vm.Meeting = vm.Ticket is null ? null : await _meetings.GetAnyByIdAsync(vm.Ticket.MeetingId);
        if (vm.Ticket is null && code.Length > 0) vm.Message = "Билет не найден среди ваших мероприятий. Проверьте код.";
    }

    /// <summary>Галочка «пришёл» в списке участников.</summary>
    [HttpPost]
    public async Task<IActionResult> ToggleCheckIn(int id, int registrationId, bool present)
    {
        var ok = await _registrations.SetCheckedInAsync(registrationId, Me, present);
        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
            return ok ? Json(new { ok, present, message = present ? "Отмечено: пришёл." : "Отметка снята." }) : BadRequest(new { ok, message = "Не удалось изменить отметку." });
        TempData[ok ? "Ok" : "Error"] = ok ? (present ? "Отмечено: пришёл." : "Отметка снята.") : "Не удалось изменить отметку.";
        return RedirectToAction(nameof(Participants), new { id });
    }

    // ---------- Мероприятия ----------

    [HttpGet]
    public async Task<IActionResult> CreateEvent()
    {
        var model = new MeetingFormViewModel();
        await FillEventOptionsAsync(model);
        return View("EventForm", model);
    }

    // Список существующих сообществ: подменённый в форме CommunityId не дойдёт до БД.
    private HashSet<int>? _communityIds;
    private async Task LoadCommunityIdsAsync() =>
        _communityIds = (await _communities.OptionsAsync()).Select(c => c.Id).ToHashSet();

    [HttpPost]
    public async Task<IActionResult> CreateEvent(MeetingFormViewModel model)
    {
        await LoadCommunityIdsAsync();
        ValidateEvent(model, null);
        var cover = await SaveImageAsync(model.Cover, "events", nameof(model.Cover));
        if (!ModelState.IsValid)
        {
            _uploads.Delete(cover);
            await FillEventOptionsAsync(model);
            return View("EventForm", model);
        }
        var id = await _meetings.CreateAsync(ToMeeting(model, cover ?? DefaultCover));
        await _tags.SetForMeetingAsync(id, model.TagIds, Tag.ParseNames(model.NewTags));
        TempData["Ok"] = "Мероприятие создано и уже в календаре.";
        return RedirectToAction("Details", "Meeting", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> EditEvent(int id)
    {
        var m = await _meetings.GetAnyByIdAsync(id);
        if (m is null) return NotFound();
        if (m.OrganizerId != Me) return Forbid();
        return View("EventForm", new MeetingFormViewModel
        {
            Id = m.Id, Title = m.Title, Description = m.Description, Category = m.Category, CommunityId = m.CommunityId,
            Date = m.EventDate.Date, Time = m.EventDate.TimeOfDay, Location = m.Location, AdditionalInfo = m.AdditionalInfo,
            CurrentCoverUrl = m.CoverImageUrl, CommunityOptions = await _communities.OptionsAsync(),
            TagIds = await _tags.IdsForMeetingAsync(m.Id), TagOptions = await _tags.AllAsync(),
        });
    }

    [HttpPost]
    public async Task<IActionResult> EditEvent(int id, MeetingFormViewModel model)
    {
        var existing = await _meetings.GetAnyByIdAsync(id);
        if (existing is null) return NotFound();
        if (existing.OrganizerId != Me) return Forbid();

        model.Id = id;
        model.CurrentCoverUrl = existing.CoverImageUrl;
        await LoadCommunityIdsAsync();
        ValidateEvent(model, existing);
        var cover = await SaveImageAsync(model.Cover, "events", nameof(model.Cover));
        if (!ModelState.IsValid)
        {
            _uploads.Delete(cover);
            await FillEventOptionsAsync(model);
            return View("EventForm", model);
        }
        var meeting = ToMeeting(model, cover ?? existing.CoverImageUrl);
        meeting.Id = id;
        await _meetings.UpdateAsync(meeting);
        await _tags.SetForMeetingAsync(id, model.TagIds, Tag.ParseNames(model.NewTags));
        if (cover is not null) _uploads.Delete(existing.CoverImageUrl);
        TempData["Ok"] = "Изменения сохранены.";
        return RedirectToAction("Details", "Meeting", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var existing = await _meetings.GetAnyByIdAsync(id);
        if (existing is null) return NotFound();
        if (existing.OrganizerId != Me) return Forbid();
        await _meetings.DeleteAsync(id, Me);
        _uploads.Delete(existing.CoverImageUrl);
        TempData["Ok"] = "Мероприятие и записи на него удалены.";
        return RedirectToAction(nameof(Events));
    }

    private void ValidateEvent(MeetingFormViewModel model, Meeting? existing)
    {
        if (!Categories.IsValid(model.Category))
            ModelState.AddModelError(nameof(model.Category), "Выберите категорию из списка.");
        if (_communityIds is not null && !_communityIds.Contains(model.CommunityId))
            ModelState.AddModelError(nameof(model.CommunityId), "Выберите сообщество из списка.");
        if (model.Date is null || model.Time is null) return;
        var when = model.Date.Value.Date + model.Time.Value;
        // Дату уже прошедшего мероприятия можно не трогать при правке текста.
        if (when < AppClock.Now && (existing is null || existing.EventDate != when))
            ModelState.AddModelError(nameof(model.Date), "Дата должна быть в будущем.");
    }

    private Meeting ToMeeting(MeetingFormViewModel f, string cover) => new()
    {
        Title = f.Title.Trim(), Description = f.Description.Trim(), Category = f.Category, CommunityId = f.CommunityId,
        EventDate = f.Date!.Value.Date + f.Time!.Value, Location = f.Location.Trim(), AdditionalInfo = f.AdditionalInfo?.Trim(),
        CoverImageUrl = cover, OrganizerId = Me,
    };

    // ---------- Публикации ----------

    [HttpGet]
    public async Task<IActionResult> CreatePost() => View("PostForm", new PostFormViewModel
    {
        PublishDate = AppClock.Today, CommunityOptions = await _communities.OptionsAsync(),
    });

    [HttpPost]
    public async Task<IActionResult> CreatePost(PostFormViewModel model)
    {
        await ValidatePostCommunityAsync(model);
        var image = await SaveImageAsync(model.Image, "posts", nameof(model.Image));
        if (!ModelState.IsValid)
        {
            _uploads.Delete(image);
            model.CommunityOptions = await _communities.OptionsAsync();
            return View("PostForm", model);
        }
        var id = await _posts.CreateAsync(new Post
        {
            Title = model.Title.Trim(), Content = model.Content.Trim(), ImageUrl = image, CommunityId = model.CommunityId,
            AuthorId = Me, CreatedAt = PublishMoment(model.PublishDate),
        });
        TempData["Ok"] = "Публикация сохранена.";
        return RedirectToAction("Details", "Post", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> EditPost(int id)
    {
        var p = await _posts.GetAnyByIdAsync(id);
        if (p is null) return NotFound();
        if (p.AuthorId != Me) return Forbid();
        return View("PostForm", new PostFormViewModel
        {
            Id = p.Id, Title = p.Title, Content = p.Content, CommunityId = p.CommunityId, PublishDate = p.CreatedAt.Date,
            CurrentImageUrl = p.ImageUrl, CommunityOptions = await _communities.OptionsAsync(),
        });
    }

    [HttpPost]
    public async Task<IActionResult> EditPost(int id, PostFormViewModel model)
    {
        var existing = await _posts.GetAnyByIdAsync(id);
        if (existing is null) return NotFound();
        if (existing.AuthorId != Me) return Forbid();

        model.Id = id;
        model.CurrentImageUrl = existing.ImageUrl;
        await ValidatePostCommunityAsync(model);
        var image = await SaveImageAsync(model.Image, "posts", nameof(model.Image));
        if (!ModelState.IsValid)
        {
            _uploads.Delete(image);
            model.CommunityOptions = await _communities.OptionsAsync();
            return View("PostForm", model);
        }
        var sameDay = model.PublishDate?.Date == existing.CreatedAt.Date;
        await _posts.UpdateAsync(new Post
        {
            Id = id, Title = model.Title.Trim(), Content = model.Content.Trim(), ImageUrl = image ?? existing.ImageUrl,
            CommunityId = model.CommunityId, AuthorId = Me, CreatedAt = sameDay ? existing.CreatedAt : PublishMoment(model.PublishDate),
        });
        if (image is not null) _uploads.Delete(existing.ImageUrl);
        TempData["Ok"] = "Публикация обновлена.";
        return RedirectToAction("Details", "Post", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> DeletePost(int id)
    {
        var existing = await _posts.GetAnyByIdAsync(id);
        if (existing is null) return NotFound();
        if (existing.AuthorId != Me) return Forbid();
        await _posts.DeleteAsync(id, Me);
        _uploads.Delete(existing.ImageUrl);
        TempData["Ok"] = "Публикация удалена.";
        return RedirectToAction(nameof(Posts));
    }

    private async Task ValidatePostCommunityAsync(PostFormViewModel model)
    {
        await LoadCommunityIdsAsync();
        if (model.CommunityId is int cid && !_communityIds!.Contains(cid))
            ModelState.AddModelError(nameof(model.CommunityId), "Выберите сообщество из списка.");
    }

    private static DateTime PublishMoment(DateTime? date) =>
        date is null || date.Value.Date == AppClock.Today ? AppClock.Now : date.Value.Date;

    private async Task<string?> SaveImageAsync(IFormFile? file, string folder, string field)
    {
        if (file is null || !ModelState.IsValid) return null;
        var result = await _uploads.SaveAsync(file, folder);
        if (result.Url is null) ModelState.AddModelError(field, result.Error!);
        return result.Url;
    }
}
