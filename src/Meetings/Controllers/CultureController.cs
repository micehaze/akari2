using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

public class CultureController : Controller
{
    private readonly ICultureRepository _culture;
    public CultureController(ICultureRepository culture) => _culture = culture;

    public async Task<IActionResult> Index(string? category) => View(new CultureIndexViewModel
    {
        Articles = await _culture.ListAsync(category, HttpContext.SelectedCountry()), Category = category,
    });

    public async Task<IActionResult> Details(int id)
    {
        var article = await _culture.GetByIdAsync(id);
        if (article is null) return NotFound();
        return View(new CultureDetailsViewModel
        {
            Article = article,
            Blocks = ArticleParser.Parse(article.Content),
            Related = await _culture.RelatedAsync(id, article.Category, 3),
        });
    }
}
