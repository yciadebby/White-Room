using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace WhiteRoom.Services;

public sealed class MailSettings
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
    public string From { get; set; } = "";
}

public sealed class PasswordResetMailer(IOptions<MailSettings> options)
{
    public async Task<bool> SendAsync(string recipient, string resetUrl, CancellationToken ct = default)
    {
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.Host) || string.IsNullOrWhiteSpace(settings.From)) return false;
        using var message = new MailMessage(settings.From, recipient)
        {
            Subject = "Reset your White Room password",
            Body = $"Use this one-time link within 30 minutes to reset your password:\n\n{resetUrl}\n\nIf you did not request this, you can ignore this email.",
            IsBodyHtml = false
        };
        using var client = new SmtpClient(settings.Host, settings.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(settings.UserName, settings.Password)
        };
        await client.SendMailAsync(message, ct);
        return true;
    }
}
