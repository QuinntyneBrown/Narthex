using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Narthex.Application.Abstractions;
using Narthex.Application.Common.Exceptions;
using Narthex.Domain;
using NodaTime;
using AppClock = Narthex.Application.Abstractions.IClock;

namespace Narthex.Infrastructure.Identity;

/// <summary>
/// One-time passcode issuance and validation for both OTP flows (L2-033). Codes are 6 digits; only a salted
/// hash (peppered HMAC over the challenge id + code) is stored, never the code or the destination address.
/// Enforces 10-minute expiry, single use, a 5-failure-per-address lock honored across resends, a 60-second
/// resend cooldown, and a 5-request-per-15-minute per-address rate limit.
/// </summary>
internal sealed class OtpService : IOtpService
{
    private static readonly Duration Expiry = Duration.FromMinutes(10);
    private static readonly Duration ResendCooldown = Duration.FromSeconds(60);
    private static readonly Duration RateWindow = Duration.FromMinutes(15);
    private static readonly Duration LockDuration = Duration.FromMinutes(15);
    private const int MaxRequestsPerWindow = 5;
    private const int MaxFailedAttempts = 5;

    private readonly IAppDbContext _dbContext;
    private readonly ISecretHasher _hasher;
    private readonly AppClock _clock;
    private readonly IEmailSender _emailSender;

    public OtpService(IAppDbContext dbContext, ISecretHasher hasher, AppClock clock, IEmailSender emailSender)
    {
        _dbContext = dbContext;
        _hasher = hasher;
        _clock = clock;
        _emailSender = emailSender;
    }

    public async Task IssueAsync(OtpPurpose purpose, string destinationAddress, CancellationToken cancellationToken = default)
    {
        var now = _clock.UtcNow;
        var destinationHash = DestinationHash(purpose, destinationAddress);
        var recent = await RecentChallengesAsync(destinationHash, purpose, now, cancellationToken);

        var latest = recent.FirstOrDefault();
        if (latest is not null && now - latest.CreatedOnUtc < ResendCooldown)
        {
            var retryAfter = SecondsUntil(latest.CreatedOnUtc + ResendCooldown, now);
            throw new TooManyRequestsException(retryAfter);
        }

        if (recent.Count >= MaxRequestsPerWindow)
        {
            var retryAfter = SecondsUntil(recent[^1].CreatedOnUtc + RateWindow, now);
            throw new TooManyRequestsException(retryAfter);
        }

        var code = GenerateCode();
        var challenge = new OtpChallenge
        {
            Id = Guid.NewGuid(),
            Purpose = purpose,
            DestinationHash = destinationHash,
            CreatedOnUtc = now,
            ExpiresOnUtc = now + Expiry,
            AttemptCount = 0,
        };
        challenge.CodeHash = _hasher.Hash($"{challenge.Id:N}:{code}");

        _dbContext.OtpChallenges.Add(challenge);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await SendCodeAsync(purpose, destinationAddress, code, cancellationToken);
    }

    public async Task<bool> ValidateAsync(OtpPurpose purpose, string destinationAddress, string code, CancellationToken cancellationToken = default)
    {
        var now = _clock.UtcNow;
        var destinationHash = DestinationHash(purpose, destinationAddress);
        var recent = await RecentChallengesAsync(destinationHash, purpose, now, cancellationToken);

        // A lock on any recent challenge for this address applies to all of them, so resending cannot reset it.
        if (recent.Any(c => c.LockedUntilUtc is { } lockedUntil && lockedUntil > now))
        {
            return false;
        }

        var challenge = recent.FirstOrDefault(c => c.ConsumedOnUtc is null && c.ExpiresOnUtc > now);
        if (challenge is null)
        {
            return false;
        }

        var candidateHash = _hasher.Hash($"{challenge.Id:N}:{code}");
        if (FixedTimeEquals(candidateHash, challenge.CodeHash))
        {
            challenge.ConsumedOnUtc = now;
            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        challenge.AttemptCount += 1;
        if (recent.Sum(c => c.AttemptCount) >= MaxFailedAttempts)
        {
            challenge.LockedUntilUtc = now + LockDuration;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return false;
    }

    private async Task<List<OtpChallenge>> RecentChallengesAsync(
        string destinationHash, OtpPurpose purpose, Instant now, CancellationToken cancellationToken)
    {
        var windowStart = now - RateWindow;
        return await _dbContext.OtpChallenges
            .Where(c => c.DestinationHash == destinationHash && c.Purpose == purpose && c.CreatedOnUtc >= windowStart)
            .OrderByDescending(c => c.CreatedOnUtc)
            .ToListAsync(cancellationToken);
    }

    private string DestinationHash(OtpPurpose purpose, string destinationAddress) =>
        _hasher.Hash($"{purpose}:{Normalize(destinationAddress)}");

    private async Task SendCodeAsync(OtpPurpose purpose, string destination, string code, CancellationToken cancellationToken)
    {
        var (subject, body) = purpose switch
        {
            OtpPurpose.SignIn => (
                "Your Narthex sign-in code",
                $"Your Narthex sign-in code is {code}. It expires in 10 minutes."),
            OtpPurpose.WorkspaceVerification => (
                "Verify your workplace for Narthex",
                $"Your Narthex workplace verification code is {code}. It expires in 10 minutes. "
                + "This is the only email Narthex will ever send to this address."),
            _ => throw new ArgumentOutOfRangeException(nameof(purpose), purpose, "Unknown OTP purpose."),
        };

        await _emailSender.SendAsync(destination, subject, body, cancellationToken);
    }

    private static string Normalize(string address) => address.Trim().ToLowerInvariant();

    private static string GenerateCode() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

    private static int SecondsUntil(Instant target, Instant now) =>
        Math.Max(1, (int)Math.Ceiling((target - now).TotalSeconds));

    private static bool FixedTimeEquals(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
