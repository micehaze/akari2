using Meetings.Data.Repositories;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

[Authorize]
public class FavoritesController : Controller
{
    private readonly IFavoriteRepository _favorites;
    private readonly IMeetingRepository _meetings;

    public FavoritesController(IFavoriteRepository favorites, IMeetingRepository meetings)
    {
        _favorites = favorites; _meetings = meetings;
    }

    public async Task<IActionResult> Index()
    {
        var all = await _favorites.ForUserAsync(User.RequireId());
        return View(new FavoritesViewModel
        {
            Upcoming = all.Where(m => !m.IsPast).ToList(),
            Past = all.Where(m => m.IsPast).ToList(),
        });
    }

    /// <summary>Кнопка «♥»: JSON для jQuery AJAX, без JavaScript — возврат на ту же страницу.</summary>
    [HttpPost]
    public async Task<IActionResult> Toggle(int id, string? returnUrl)
    {
        if (await _meetings.GetByIdAsync(id) is null) return NotFound();
        var favorite = await _favorites.ToggleAsync(User.RequireId(), id);
        var message = favorite ? "Добавлено в избранное ♥" : "Убрано из избранного.";
        if (Request.Headers.XRequestedWith == "XMLHttpRequest") return Json(new { ok = true, favorite, message });
        TempData["Ok"] = message;
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Details", "Meeting", new { id });
    }
}
