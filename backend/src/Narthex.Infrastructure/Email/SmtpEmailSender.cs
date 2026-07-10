using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using Narthex.Application.Abstractions;

namespace Narthex.Infrastructure.Email;

/// <summary>
/// Sends plain-text mail over SMTP via MailKit — Mailpit in dev (no TLS/auth), a real relay in prod. Recipient
/// resolution is the caller's responsibility; this class does not decide who receives mail (L2-028).
/// </summary>
internal sealed class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;

    public SmtpEmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAsync(string toAddress, string subject, string body, CancellationToken cancellationToken = default)
    {
        var smtp = _configuration.GetSection("Smtp");
        var host = smtp["Host"] ?? "localhost";
        var port = int.TryParse(smtp["Port"], out var parsedPort) ? parsedPort : 1025;
        var fromAddress = smtp["FromAddress"] ?? "no-reply@narthex.local";
        var fromName = smtp["FromName"] ?? "Narthex";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(fromName, fromAddress));
        message.To.Add(MailboxAddress.Parse(toAddress));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.None, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }
}
