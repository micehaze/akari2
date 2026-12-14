using System.Net;
using System.Net.Mail;

namespace Meetings.Services;

public record EmailResult(bool Sent, string? SavedPath);

public interface IEmailSender
{
    /// <summary>Отправляет письмо. Если SMTP не настроен, сохраняет письмо в App_Data/mail и возвращает Sent = false.</summary>
    Task<EmailResult> SendAsync(string to, string subject, string html);
}

/// <summary>
/// Письма через SMTP из настроек Smtp (Host, Port, User, Password, From, EnableSsl).
/// Подойдёт почта Яндекса или Gmail с паролем приложения. Без настроек письмо пишется в файл:
/// так восстановление пароля можно проверить на локальном компьютере.
/// </summary>
public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<SmtpEmailSender> _log;

    public SmtpEmailSender(IConfiguration config, IWebHostEnvironment env, ILogger<SmtpEmailSender> log)
    {
        _config = config; _env = env; _log = log;
    }

    public async Task<EmailResult> SendAsync(string to, string subject, string html)
    {
        var s = _config.GetSection("Smtp");
        var host = s["Host"];
        if (!string.IsNullOrWhiteSpace(host))
        {
            try
            {
                using var client = new SmtpClient(host, s.GetValue("Port", 587))
                {
                    EnableSsl = s.GetValue("EnableSsl", true),
                    Credentials = new NetworkCredential(s["User"], s["Password"]),
                };
                using var message = new MailMessage(s["From"] ?? s["User"] ?? "", to, subject, html) { IsBodyHtml = true };
                // Хостинг может молча не выпускать почту наружу: ждём не дольше 15 секунд и сохраняем письмо в файл.
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                await client.SendMailAsync(message, cts.Token);
                return new EmailResult(true, null);
            }
            catch (Exception e) when (e is SmtpException or InvalidOperationException or FormatException or ArgumentException or OperationCanceledException)
            {
                _log.LogError(e, "Письмо на {To} не отправлено", to);
            }
        }
        var dir = Path.Combine(_env.ContentRootPath, "App_Data", "mail");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.html");
        await File.WriteAllTextAsync(path, $"<!-- Кому: {WebUtility.HtmlEncode(to)} | Тема: {WebUtility.HtmlEncode(subject)} -->\n{html}");
        return new EmailResult(false, path);
    }
}
