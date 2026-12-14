using Meetings.Models;

namespace Meetings.Services;

/// <summary>
/// Фильтр по стране для всего сайта. Выбор приходит параметром ?country=Japan
/// (или ?country=all для сброса) и запоминается в cookie, поэтому действует во всех разделах.
/// </summary>
public static class CountryFilter
{
    public const string QueryKey = "country";
    public const string CookieName = "akari.country";
    public const string AllValue = "all";
    private const string ItemKey = "akari.country";

    public static IApplicationBuilder UseCountryFilter(this IApplicationBuilder app) => app.Use(async (ctx, next) =>
    {
        string? selected = null;
        if (ctx.Request.Query.TryGetValue(QueryKey, out var fromQuery))
        {
            var value = fromQuery.ToString();
            if (Countries.IsValid(value))
            {
                selected = value;
                ctx.Response.Cookies.Append(CookieName, value, new CookieOptions
                {
                    HttpOnly = true, IsEssential = true, SameSite = SameSiteMode.Lax, MaxAge = TimeSpan.FromDays(365),
                });
            }
            else ctx.Response.Cookies.Delete(CookieName);
        }
        else if (ctx.Request.Cookies.TryGetValue(CookieName, out var fromCookie) && Countries.IsValid(fromCookie))
        {
            selected = fromCookie;
        }
        ctx.Items[ItemKey] = selected;
        await next();
    });

    /// <summary>Выбранная страна или null, если показываются все.</summary>
    public static string? SelectedCountry(this HttpContext ctx) => ctx.Items[ItemKey] as string;
}
