using System.Security.Claims;
using Meetings.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Meetings.Services;

public interface IAuthService
{
    Task SignInAsync(User user, bool persistent);
    Task SignOutAsync();
}

public class AuthService : IAuthService
{
    private readonly IHttpContextAccessor _http;
    public AuthService(IHttpContextAccessor http) => _http = http;

    public Task SignInAsync(User user, bool persistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role),
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        return _http.HttpContext!.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = persistent });
    }

    public Task SignOutAsync() => _http.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
}

public static class ClaimsExtensions
{
    public static int? GetId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    /// <summary>Для действий под [Authorize]: идентификатор там есть всегда.</summary>
    public static int RequireId(this ClaimsPrincipal user) =>
        user.GetId() ?? throw new InvalidOperationException("Пользователь не авторизован.");
}
