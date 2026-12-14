using Meetings.Data.Repositories;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

/// <summary>
/// Поиск по всем разделам сразу. Без текста запроса показывает всё,
/// что относится к выбранной стране: сообщества, ближайшие встречи и статьи.
/// </summary>
public class SearchController : Controller
{
    private readonly ICommunityRepository _communities;
    private readonly IMeetingRepository _meetings;
    private readonly ICultureRepository _culture;

    public SearchController(ICommunityRepository communities, IMeetingRepository meetings, ICultureRepository culture)
    {
        _communities = communities; _meetings = meetings; _culture = culture;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var country = HttpContext.SelectedCountry();
        var query = q?.Trim();
        if (query is { Length: > 100 }) query = query[..100];
        return View(new SearchViewModel
        {
            Query = query, Country = country,
            Communities = await _communities.SearchAsync(null, query, country),
            Meetings = await _meetings.SearchUpcomingAsync(null, query, country),
            Articles = await _culture.SearchAsync(query, country),
        });
    }
}
