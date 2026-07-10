using System.Text.RegularExpressions;
using Serilog.Core;
using Serilog.Events;

namespace Narthex.Api.Logging;

/// <summary>
/// Redaction policy for structured logs (L2-031 c4): masks email addresses and bearer/JWT tokens in every
/// string-valued log property before it is written, so no email, notification address, or access token can
/// reach the logs even if it slips into a message or a request path. Salted work-address and code hashes are
/// never logged (they live only in the database), and this enricher is a defense-in-depth backstop.
/// </summary>
public sealed partial class SensitiveDataMaskingEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        foreach (var key in logEvent.Properties.Keys.ToArray())
        {
            if (logEvent.Properties[key] is ScalarValue { Value: string original })
            {
                var masked = Mask(original);
                if (!string.Equals(masked, original, StringComparison.Ordinal))
                {
                    logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty(key, masked));
                }
            }
        }
    }

    private static string Mask(string value)
    {
        var result = EmailRegex().Replace(value, "[redacted-email]");
        result = BearerRegex().Replace(result, "Bearer [redacted-token]");
        result = JwtRegex().Replace(result, "[redacted-token]");
        return result;
    }

    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"[Bb]earer\s+[A-Za-z0-9._~+/=-]+")]
    private static partial Regex BearerRegex();

    [GeneratedRegex(@"eyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+")]
    private static partial Regex JwtRegex();
}
