using Meetings.Data.Repositories;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

public class HomeController : Controller
{
    private readonly ICommunityRepository _communities;
    private readonly IMeetingRepository _meetings;
    private readonly IPostRepository _posts;
    private readonly ICultureRepository _culture;
    private readonly IDailyFactRepository _facts;
    private readonly ITagRepository _tags;

    public HomeController(ICommunityRepository communities, IMeetingRepository meetings, IPostRepository posts,
        ICultureRepository culture, IDailyFactRepository facts, ITagRepository tags)
    {
        _communities = communities; _meetings = meetings; _posts = posts; _culture = culture; _facts = facts; _tags = tags;
    }

    public async Task<IActionResult> Index()
    {
        var country = HttpContext.SelectedCountry();
        var posters = await _meetings.UpcomingAsync(12, country);
        return View(new HomeViewModel
        {
            Communities = await _communities.FeaturedAsync(6, country),
            LanternPosters = posters,
            Upcoming = posters.Take(4).ToList(),
            Highlights = await _posts.RecentAsync(4, country),
            Articles = await _culture.ListAsync(null, country, 3),
            Fact = await _facts.GetForDateAsync(AppClock.Today),
            Tags = await _tags.PopularAsync(12, country),
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View("Status", 500);

    [Route("Home/Status/{code:int}")]
    public IActionResult Status(int code) => View("Status", code);
}
