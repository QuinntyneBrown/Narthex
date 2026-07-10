namespace Narthex.Application.Abstractions;

/// <summary>
/// Sends a single email. Recipient resolution is the caller's responsibility and must honour the channel
/// discipline: all product mail goes to the personal notification address, the sole exception being the
/// work-verification OTP (L2-028).
/// </summary>
public interface IEmailSender
{
    Task SendAsync(string toAddress, string subject, string body, CancellationToken cancellationToken = default);
}
