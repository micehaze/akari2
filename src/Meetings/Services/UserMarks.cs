using Meetings.Data.Repositories;

namespace Meetings.Services;

public record MeetingMarks(HashSet<int> Registered, HashSet<int> Favorites)
{
    public static readonly MeetingMarks Empty = new(new HashSet<int>(), new HashSet<int>());
}

public interface IUserMarks
{
    /// <summary>На какие встречи текущий пользователь записан и какие добавил в избранное. Один запрос на страницу.</summary>
    Task<MeetingMarks> GetAsync();
}

/// <summary>Нужен кнопкам «+» и «♥» на карточках: без него каждая карточка ходила бы в БД сама.</summary>
public class UserMarks : IUserMarks
{
    private readonly IHttpContextAccessor _http;
    private readonly IRegistrationRepository _registrations;
    private readonly IFavoriteRepository _favorites;
    private MeetingMarks? _cached;

    public UserMarks(IHttpContextAccessor http, IRegistrationRepository registrations, IFavoriteRepository favorites)
    {
        _http = http; _registrations = registrations; _favorites = favorites;
    }

    public async Task<MeetingMarks> GetAsync()
    {
        if (_cached is not null) return _cached;
        var id = _http.HttpContext?.User.GetId();
        _cached = id is int uid
            ? new MeetingMarks(await _registrations.MeetingIdsForUserAsync(uid), await _favorites.MeetingIdsForUserAsync(uid))
            : MeetingMarks.Empty;
        return _cached;
    }
}
