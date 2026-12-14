using Meetings.Data.Repositories;
using Meetings.Models.ViewModels;
using Meetings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meetings.Controllers;

/// <summary>
/// Страница «Фандом»: кнопки стран посередине, популярные теги ниже, карточки мероприятий внизу.
/// Страна берётся из общего фильтра сайта (?country= и cookie), тег — из адреса ?tag=.
/// </summary>
public class FandomController : Controller
{
    private readonly IMeetingRepository _meetings;
    private readonly ITagRepository _tags;

    public FandomController(IMeetingRepository meetings, ITagRepository tags)
    {
        _meetings = meetings; _tags = tags;
    }

    public async Task<IActionResult> Index(int? tag)
    {
        var country = HttpContext.SelectedCountry();
        var selected = tag is int id ? await _tags.GetByIdAsync(id) : null;
        return View(new FandomViewModel
        {
            Country = country,
            TagId = selected?.Id,
            TagName = selected?.Name,
            Tags = await _tags.PopularAsync(24, country),
            Meetings = await _meetings.FandomAsync(country, selected?.Id),
        });
    }
}
