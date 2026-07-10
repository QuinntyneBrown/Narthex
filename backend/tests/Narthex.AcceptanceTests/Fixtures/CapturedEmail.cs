using System.Text.RegularExpressions;

namespace Narthex.AcceptanceTests.Fixtures;

/// <summary>A message captured by <see cref="CapturingEmailSender"/>. <see cref="Code"/> extracts the OTP for confirm flows.</summary>
public sealed partial record CapturedEmail(string To, string Subject, string Body)
{
    public string? Code => SixDigits().Match(Body) is { Success: true } match ? match.Value : null;

    [GeneratedRegex(@"\b\d{6}\b")]
    private static partial Regex SixDigits();
}
