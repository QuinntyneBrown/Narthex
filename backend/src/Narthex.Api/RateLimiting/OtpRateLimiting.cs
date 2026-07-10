using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Narthex.Api.RateLimiting;

/// <summary>
/// IP-partitioned rate limit for the two OTP-request endpoints: at most 5 requests per source IP per 15
/// minutes, rejected with 429 + Retry-After (L2-033 c4, IP dimension). The per-address dimension and the
/// 60-second resend cooldown are enforced in the OTP service.
/// </summary>
public static class OtpRateLimiting
{
    public const string PolicyName = "otp";

    private const int PermitLimit = 5;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(15);

    public static IServiceCollection AddOtpRateLimiter(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.AddPolicy(PolicyName, httpContext =>
            {
                var partitionKey = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = PermitLimit,
                    Window = Window,
                    QueueLimit = 0,
                });
            });

            options.OnRejected = async (context, cancellationToken) =>
            {
                var response = context.HttpContext.Response;
                response.StatusCode = StatusCodes.Status429TooManyRequests;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    response.Headers.RetryAfter =
                        ((int)retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                }

                response.ContentType = "application/json";
                await response.WriteAsync(
                    $"{{\"correlationId\":\"{context.HttpContext.TraceIdentifier}\",\"message\":\"Too many requests. Please wait and try again.\"}}",
                    cancellationToken);
            };
        });
}
