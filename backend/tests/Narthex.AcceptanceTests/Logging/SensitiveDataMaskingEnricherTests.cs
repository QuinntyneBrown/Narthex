// Traces to: L2-031
using Narthex.Api.Logging;
using Serilog.Core;
using Serilog.Events;
using Serilog.Parsing;
using Xunit;

namespace Narthex.AcceptanceTests.Logging;

/// <summary>
/// Proves the log redaction policy masks emails and bearer/JWT tokens in log properties, so neither the
/// property values nor the rendered message can leak them (L2-031 c4). No database required.
/// </summary>
public sealed class SensitiveDataMaskingEnricherTests
{
    [Fact]
    public void Masks_email_and_bearer_token_in_properties_and_rendered_message()
    {
        var enricher = new SensitiveDataMaskingEnricher();
        var template = new MessageTemplateParser().Parse("{Email} {Authorization}");
        var logEvent = new LogEvent(
            DateTimeOffset.UtcNow,
            LogEventLevel.Information,
            exception: null,
            template,
            new[]
            {
                new LogEventProperty("Email", new ScalarValue("alice@example.com")),
                new LogEventProperty("Authorization", new ScalarValue("Bearer eyJhbGciOi.eyJzdWIi.SflKxwRJ")),
            });

        enricher.Enrich(logEvent, new ScalarPropertyFactory());

        var email = (string)((ScalarValue)logEvent.Properties["Email"]).Value!;
        var authorization = (string)((ScalarValue)logEvent.Properties["Authorization"]).Value!;
        var rendered = logEvent.RenderMessage();

        Assert.Equal("[redacted-email]", email);
        Assert.Equal("Bearer [redacted-token]", authorization);
        Assert.DoesNotContain("alice@example.com", rendered);
        Assert.DoesNotContain("eyJhbGciOi", rendered);
    }

    private sealed class ScalarPropertyFactory : ILogEventPropertyFactory
    {
        public LogEventProperty CreateProperty(string name, object? value, bool destructureObjects = false) =>
            new(name, new ScalarValue(value));
    }
}
