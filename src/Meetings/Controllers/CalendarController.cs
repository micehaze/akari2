using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

public class CalendarController : Controller
{
    private readonly IMeetingRepository _meetings;
    private readonly IUserMarks _marks;
    public CalendarController(IMeetingRepository meetings, IUserMarks marks) { _meetings = meetings; _marks = marks; }

    public async Task<IActionResult> Index() =>
        View(new CalendarViewModel { Upcoming = await _meetings.UpcomingAsync(6, HttpContext.SelectedCountry()) });

    /// <summary>Мероприятия месяца из таблицы Meetings, новое мероприятие появляется здесь сразу.</summary>
    [HttpGet]
    public async Task<IActionResult> Events(int year, int month, string? category)
    {
        if (year is < 2000 or > 2100 || month is < 1 or > 12) return BadRequest();
        var from = new DateTime(year, month, 1);
        var items = await _meetings.InRangeAsync(from, from.AddMonths(1), category, HttpContext.SelectedCountry());
        var marks = await _marks.GetAsync();
        var signedIn = User.Identity?.IsAuthenticated == true;
        var back = Url.Action("Index", "Calendar");
        // Состояние кнопок «+» и «♥» приходит вместе с событиями: список справа рисует JavaScript.
        return Json(items.Select(m =>
        {
            var c = Categories.Find(m.Category);
            return new
            {
                id = m.Id, title = m.Title, day = m.EventDate.Day, time = m.EventDate.ToString("HH:mm"),
                location = m.Location, category = c.Short, slug = c.Slug, color = c.Color,
                url = Url.Action("Details", "Meeting", new { id = m.Id }),
                past = m.IsPast, signedIn,
                registered = marks.Registered.Contains(m.Id), favorite = marks.Favorites.Contains(m.Id),
                joinUrl = Url.Action("Register", "Meeting", new { id = m.Id }),
                leaveUrl = Url.Action("Cancel", "Meeting", new { id = m.Id }),
                favUrl = Url.Action("Toggle", "Favorites", new { id = m.Id, returnUrl = back }),
            };
        }));
    }
}
