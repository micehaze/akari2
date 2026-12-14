using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

public class CommunityController : Controller
{
    private readonly ICommunityRepository _communities;
    private readonly IMeetingRepository _meetings;
    private readonly IPostRepository _posts;
    private readonly IImageUploadService _uploads;
    private readonly IMemoryRepository _memories;

    public CommunityController(ICommunityRepository communities, IMeetingRepository meetings, IPostRepository posts,
        IImageUploadService uploads, IMemoryRepository memories)
    {
        _communities = communities; _meetings = meetings; _posts = posts; _uploads = uploads; _memories = memories;
    }

    public async Task<IActionResult> Index(string? category, string? q) => View(new CommunityCatalogViewModel
    {
        Communities = await _communities.SearchAsync(category, q, HttpContext.SelectedCountry()), Category = category, Search = q,
    });

    public async Task<IActionResult> Details(int id)
    {
        var community = await _communities.GetByIdAsync(id);
        if (community is null) return NotFound();
        var userId = User.GetId();
        return View(new CommunityDetailsViewModel
        {
            Community = community,
            Images = await _communities.GetImagesAsync(id),
            Upcoming = await _meetings.UpcomingByCommunityAsync(id),
            Posts = await _posts.ByCommunityAsync(id),
            Related = await _communities.RelatedAsync(id, community.Category, 3),
            CanAddPhotos = await CanAddPhotosAsync(userId, id),
            Reviews = await _memories.CommunityReviewsAsync(id, 4),
            Memories = await _memories.CommunityPhotosAsync(id, 8),
        });
    }

    /// <summary>Добавлять фото может организатор, у которого есть мероприятие в этом сообществе.</summary>
    [HttpPost, Authorize(Roles = Roles.Organizer)]
    public async Task<IActionResult> AddPhoto(int id, IFormFile? photo, string? caption)
    {
        if (await _communities.GetByIdAsync(id) is null) return NotFound();
        if (!await CanAddPhotosAsync(User.GetId(), id)) return Forbid();

        if (photo is null) TempData["Error"] = "Выберите файл.";
        else
        {
            var result = await _uploads.SaveAsync(photo, "gallery");
            if (result.Url is null) TempData["Error"] = result.Error;
            else
            {
                var text = caption?.Trim();
                await _communities.AddImageAsync(id, result.Url, string.IsNullOrEmpty(text) ? null : text[..Math.Min(text.Length, 200)]);
                TempData["Ok"] = "Фото добавлено в галерею.";
            }
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<bool> CanAddPhotosAsync(int? userId, int communityId) =>
        userId is int uid && User.IsInRole(Roles.Organizer) && await _meetings.OrganizerActiveInCommunityAsync(uid, communityId);
}
