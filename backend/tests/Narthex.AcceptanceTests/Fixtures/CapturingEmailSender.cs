using System.Collections.Concurrent;
using Narthex.Application.Abstractions;

namespace Narthex.AcceptanceTests.Fixtures;

/// <summary>
/// Test <see cref="IEmailSender"/> that records every message instead of sending it, so tests can read OTP
/// codes and assert channel discipline — e.g. that the only mail ever sent to a work address is its
/// verification OTP (L2-028).
/// </summary>
public sealed class CapturingEmailSender : IEmailSender
{
    private readonly ConcurrentQueue<CapturedEmail> _messages = new();

    public Task SendAsync(string toAddress, string subject, string body, CancellationToken cancellationToken = default)
    {
        _messages.Enqueue(new CapturedEmail(toAddress, subject, body));
        return Task.CompletedTask;
    }

    public IReadOnlyList<CapturedEmail> MessagesTo(string address) =>
        _messages.Where(m => string.Equals(m.To, address, StringComparison.OrdinalIgnoreCase)).ToList();

    public CapturedEmail? LatestTo(string address) => MessagesTo(address).LastOrDefault();
}
