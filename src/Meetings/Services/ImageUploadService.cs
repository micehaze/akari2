namespace Meetings.Services;

public record UploadResult(string? Url, string? Error);

public interface IImageUploadService
{
    Task<UploadResult> SaveAsync(IFormFile file, string folder);
    void Delete(string? url);
}

/// <summary>Файлы лежат в wwwroot/uploads, в БД хранится только путь. SVG не принимается: он может содержать скрипты.</summary>
public class ImageUploadService : IImageUploadService
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private static readonly string[] Folders = { "events", "posts", "gallery", "avatars", "communities", "culture", "facts", "memories" };
    private readonly IWebHostEnvironment _env;
    public ImageUploadService(IWebHostEnvironment env) => _env = env;

    public async Task<UploadResult> SaveAsync(IFormFile file, string folder)
    {
        if (!Folders.Contains(folder)) throw new ArgumentException("Неизвестная папка загрузки.", nameof(folder));
        if (file.Length == 0) return new(null, "Файл пуст.");
        if (file.Length > MaxBytes) return new(null, "Файл больше 5 МБ.");

        var header = new byte[12];
        await using (var probe = file.OpenReadStream())
        {
            var read = await probe.ReadAsync(header);
            if (read < header.Length) return new(null, "Файл повреждён.");
        }
        // Расширение определяем по содержимому, имя от клиента не используем.
        var extension = Detect(header);
        if (extension is null) return new(null, "Подойдут только JPG, PNG, WEBP или GIF.");

        var directory = Path.Combine(_env.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(directory);
        var name = Guid.NewGuid().ToString("N") + extension;
        await using (var target = File.Create(Path.Combine(directory, name)))
            await file.CopyToAsync(target);
        return new($"/uploads/{folder}/{name}", null);
    }

    public void Delete(string? url)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith("/uploads/")) return;
        var root = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));
        var path = Path.GetFullPath(Path.Combine(_env.WebRootPath, url.TrimStart('/')));
        if (path.StartsWith(root + Path.DirectorySeparatorChar) && File.Exists(path)) File.Delete(path);
    }

    private static string? Detect(byte[] h)
    {
        if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";
        if (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) return ".png";
        if (h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x38) return ".gif";
        if (h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46 &&
            h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50) return ".webp";
        return null;
    }
}
