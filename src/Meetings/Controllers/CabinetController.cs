using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

/// <summary>
/// Личный кабинет по структуре сайта: слева календарь с мероприятиями пользователя и тегами над ним,
/// справа карточка выбранного мероприятия, внизу панель организатора с макетом пустой карточки.
/// </summary>
[Authorize]
public class CabinetController : Controller
{
    private readonly IUserRepository _users;
    private readonly IRegistrationRepository _registrations;
    private readonly IFavoriteRepository _favorites;
    private readonly IMeetingRepository _meetings;
    private readonly ICommunityRepository _communities;
    private readonly ITagRepository _tags;
    private readonly IAuthService _auth;

    public CabinetController(IUserRepository users, IRegistrationRepository registrations, IFavoriteRepository favorites,
        IMeetingRepository meetings, ICommunityRepository communities, ITagRepository tags, IAuthService auth)
    {
        _users = users; _registrations = registrations; _favorites = favorites; _meetings = meetings;
        _communities = communities; _tags = tags; _auth = auth;
    }

    public async Task<IActionResult> Index()
    {
        var id = User.RequireId();
        var user = await _users.GetByIdAsync(id);
        if (user is null) { await _auth.SignOutAsync(); return RedirectToAction("Login", "Account"); }

        var upcoming = await _registrations.ForUserAsync(id, true);
        var history = await _registrations.ForUserAsync(id, false);
        var favorites = await _favorites.ForUserAsync(id);
        var registeredIds = upcoming.Concat(history).Select(m => m.Id).ToHashSet();
        var favoriteIds = favorites.Select(m => m.Id).ToHashSet();

        // В календаре мероприятия, на которые пользователь записан, и избранные.
        var all = upcoming.Concat(history).Concat(favorites.Where(m => !registeredIds.Contains(m.Id)))
            .OrderBy(m => m.EventDate).ToList();
        var events = all.Select(m => new CabinetEvent(
            m.Id, m.Title, m.EventDate.ToString("d MMMM yyyy, dddd"), m.EventDate.Day, m.EventDate.Month, m.EventDate.Year,
            m.EventDate.ToString("HH:mm"), m.Location, m.CoverImageUrl,
            m.Description.Length > 360 ? m.Description[..360].TrimEnd() + "…" : m.Description,
            Categories.Find(m.Category).Color, Url.Action("Details", "Meeting", new { id = m.Id }) ?? "#",
            m.IsPast, favoriteIds.Contains(m.Id), registeredIds.Contains(m.Id), m.Tags.Select(t => t.Name).ToList(),
            registeredIds.Contains(m.Id) && !m.IsPast ? Url.Action("Ticket", "Cabinet", new { id = m.Id }) : null,
            Url.Action("Ics", "Meeting", new { id = m.Id }) ?? "#", MapLinks.Yandex(m.Location))).ToList();

        var vm = new CabinetViewModel
        {
            User = user,
            Events = events,
            Tags = all.SelectMany(m => m.Tags).Select(t => t.Name).Distinct().OrderBy(n => n).ToList(),
            UpcomingCount = upcoming.Count,
            FavoriteCount = favorites.Count,
            IsOrganizer = user.Role == Roles.Organizer,
        };
        if (vm.IsOrganizer)
        {
            vm.Editor = new MeetingFormViewModel
            {
                CommunityOptions = await _communities.OptionsAsync(),
                TagOptions = await _tags.AllAsync(),
            };
            vm.MyEvents = (await _meetings.ByOrganizerAsync(id)).Take(4).ToList();
        }
        return View(vm);
    }

    /// <summary>Билет на встречу: QR-код со ссылкой для организатора и тот же код текстом.</summary>
    public async Task<IActionResult> Ticket(int id)
    {
        var meeting = await _meetings.GetByIdAsync(id);
        if (meeting is null) return NotFound();
        var ticket = await _registrations.TicketAsync(User.RequireId(), id);
        if (ticket?.TicketCode is null)
        {
            TempData["Error"] = "Билет появится после записи на встречу.";
            return RedirectToAction("Details", "Meeting", new { id });
        }
        return View(new TicketViewModel
        {
            Meeting = meeting, Ticket = ticket,
            CheckInUrl = Url.Action("CheckIn", "Organizer", new { code = ticket.TicketCode }, Request.Scheme) ?? "",
        });
    }
}
