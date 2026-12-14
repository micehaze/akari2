using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

public class MeetingController : Controller
{
    private readonly IMeetingRepository _meetings;
    private readonly IRegistrationRepository _registrations;
    private readonly IFavoriteRepository _favorites;
    private readonly IMemoryRepository _memories;
    private readonly IImageUploadService _uploads;

    public MeetingController(IMeetingRepository meetings, IRegistrationRepository registrations, IFavoriteRepository favorites,
        IMemoryRepository memories, IImageUploadService uploads)
    {
        _meetings = meetings; _registrations = registrations; _favorites = favorites; _memories = memories; _uploads = uploads;
    }

    public async Task<IActionResult> Index(string? category, string? q) => View(new MeetingCatalogViewModel
    {
        Meetings = await _meetings.SearchUpcomingAsync(category, q, HttpContext.SelectedCountry()), Category = category, Search = q,
    });

    public async Task<IActionResult> Details(int id)
    {
        // Скрытое модератором видят только автор и админ, остальным — 404.
        var meeting = await _meetings.GetAnyByIdAsync(id);
        var userId = User.GetId();
        if (meeting is null || (meeting.IsHidden && userId != meeting.OrganizerId && !User.IsInRole(Roles.Admin))) return NotFound();
        var vm = new MeetingDetailsViewModel
        {
            Meeting = meeting,
            IsRegistered = userId is int uid && await _registrations.IsRegisteredAsync(uid, id),
            IsFavorite = userId is int fid && await _favorites.IsFavoriteAsync(fid, id),
            IsOwner = userId == meeting.OrganizerId,
        };
        if (meeting.IsPast)
        {
            vm.Reviews = await _memories.ReviewsAsync(id);
            vm.Photos = await _memories.PhotosAsync(id);
            vm.CanShare = vm.IsRegistered || vm.IsOwner;
            vm.MyReview = vm.Reviews.FirstOrDefault(r => r.UserId == userId);
        }
        return View(vm);
    }

    /// <summary>«Добавить в календарь»: файл .ics с напоминаниями за день и за час.</summary>
    [HttpGet]
    public async Task<IActionResult> Ics(int id)
    {
        var meeting = await _meetings.GetByIdAsync(id);
        if (meeting is null) return NotFound();
        var url = Url.Action(nameof(Details), "Meeting", new { id }, Request.Scheme) ?? "";
        var text = CalendarFile.Build(meeting, url, DateTime.UtcNow);
        return File(System.Text.Encoding.UTF8.GetBytes(text), "text/calendar; charset=utf-8", CalendarFile.FileName(meeting));
    }

    private async Task<(Meeting? Meeting, string? Error)> CheckShareAsync(int id)
    {
        var meeting = await _meetings.GetByIdAsync(id);
        if (meeting is null) return (null, null);
        var uid = User.RequireId();
        if (!meeting.IsPast) return (meeting, "Отзывы и фото можно добавить, когда встреча пройдёт.");
        if (meeting.OrganizerId != uid && !await _registrations.IsRegisteredAsync(uid, id))
            return (meeting, "Отзывы и фото оставляют те, кто был записан на встречу.");
        return (meeting, null);
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> AddReview(int id, int rating, string? text)
    {
        var (meeting, error) = await CheckShareAsync(id);
        if (meeting is null) return NotFound();
        text = (text ?? "").Trim();
        if (error is null && rating is < 1 or > 5) error = "Поставьте оценку от 1 до 5.";
        if (error is null && text.Length is < 3 or > 1000) error = "Отзыв: от 3 до 1000 символов.";
        if (error is not null) TempData["Error"] = error;
        else
        {
            await _memories.SaveReviewAsync(id, User.RequireId(), rating, text);
            TempData["Ok"] = "Спасибо за отзыв!";
        }
        return Redirect(Url.Action(nameof(Details), new { id }) + "#memories");
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> AddPhoto(int id, IFormFile? photo, string? caption)
    {
        var (meeting, error) = await CheckShareAsync(id);
        if (meeting is null) return NotFound();
        if (error is null && photo is null) error = "Выберите фото.";
        if (error is null)
        {
            var saved = await _uploads.SaveAsync(photo!, "memories");
            if (saved.Url is null) error = saved.Error;
            else
            {
                caption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim();
                if (caption is { Length: > 200 }) caption = caption[..200];
                await _memories.AddPhotoAsync(id, User.RequireId(), saved.Url, caption);
                TempData["Ok"] = "Фото добавлено в историю встречи.";
            }
        }
        if (error is not null) TempData["Error"] = error;
        return Redirect(Url.Action(nameof(Details), new { id }) + "#memories");
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Register(int id)
    {
        var meeting = await _meetings.GetByIdAsync(id);
        if (meeting is null) return NotFound();
        if (meeting.IsPast) return Reply(id, false, "Это мероприятие уже прошло.", await _registrations.CountAsync(id), false);

        var created = await _registrations.RegisterAsync(User.RequireId(), id);
        return Reply(id, true, created ? "Вы записаны!" : "Вы уже записаны.", await _registrations.CountAsync(id), true);
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Cancel(int id)
    {
        var meeting = await _meetings.GetByIdAsync(id);
        if (meeting is null) return NotFound();
        if (meeting.IsPast) return Reply(id, false, "Прошедшее мероприятие отменить нельзя.", await _registrations.CountAsync(id), true);

        await _registrations.CancelAsync(User.RequireId(), id);
        return Reply(id, true, "Запись отменена.", await _registrations.CountAsync(id), false);
    }

    /// <summary>JSON для jQuery AJAX; без JavaScript та же форма работает через редирект.</summary>
    private IActionResult Reply(int id, bool ok, string message, int count, bool registered)
    {
        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
            return ok ? Json(new { ok, message, count, registered }) : BadRequest(new { ok, message, count, registered });
        TempData[ok ? "Ok" : "Error"] = message;
        return RedirectToAction(nameof(Details), new { id });
    }
}
