using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

public class PostController : Controller
{
    private readonly IPostRepository _posts;
    public PostController(IPostRepository posts) => _posts = posts;

    public async Task<IActionResult> Details(int id)
    {
        var post = await _posts.GetAnyByIdAsync(id);
        var me = User.GetId();
        // Запланированная публикация видна только автору, скрытая модератором — автору и админу.
        if (post is null || (post.CreatedAt > AppClock.Now && post.AuthorId != me)
            || (post.IsHidden && post.AuthorId != me && !User.IsInRole(Roles.Admin))) return NotFound();
        return View(post);
    }
}
