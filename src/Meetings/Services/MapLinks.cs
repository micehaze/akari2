namespace Meetings.Services;

public static class MapLinks
{
    /// <summary>Поиск адреса на Яндекс Картах. На телефоне откроется приложение карт, если оно есть.</summary>
    public static string Yandex(string? location) =>
        "https://yandex.ru/maps/?text=" + Uri.EscapeDataString((location ?? "").Trim());
}
