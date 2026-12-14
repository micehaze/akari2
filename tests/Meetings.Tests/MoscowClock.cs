using Meetings.Services;

namespace Meetings.Tests;

/// <summary>Все тесты считают время по Москве, как сайт по умолчанию (UTC+3, без перехода на летнее время).</summary>
public static class MoscowClock
{
    private static readonly object Gate = new();
    private static bool _done;

    public static void Use()
    {
        lock (Gate)
        {
            if (_done) return;
            AppClock.Configure("Europe/Moscow");
            _done = true;
        }
    }
}
