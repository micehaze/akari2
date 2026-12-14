using Meetings.Data.Repositories;
using Meetings.Models;
using Meetings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meetings.Controllers;

/// <summary>Кнопка «Пожаловаться» на мероприятии, публикации, отзыве и фото. Жалобы разбирает админ.</summary>
[Authorize]
public class ReportController : Controller
{
    private readonly IReportRepository _reports;
    public ReportController(IReportRepository reports) => _reports = reports;

    [HttpPost, EnableRateLimiting("auth")]
    public async Task<IActionResult> Create(string targetType, int targetId, string? reason, string? returnUrl)
    {
        reason = (reason ?? "").Trim();
        string message; var ok = false;
        if (!ReportTargets.All.Contains(targetType) || targetId <= 0) message = "Не удалось отправить жалобу.";
        else if (reason.Length is < 5 or > 500) message = "Опишите причину: от 5 до 500 символов.";
        else
        {
            await _reports.CreateAsync(User.RequireId(), targetType, targetId, reason);
            message = "Жалоба отправлена. Администратор проверит её.";
            ok = true;
        }
        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
            return ok ? Json(new { ok, message }) : BadRequest(new { ok, message });
        TempData[ok ? "Ok" : "Error"] = message;
        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
    }
}
