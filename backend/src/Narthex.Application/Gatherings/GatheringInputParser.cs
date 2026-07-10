using Narthex.Domain;
using NodaTime;
using NodaTime.Text;

namespace Narthex.Application.Gatherings;

/// <summary>
/// Parses and validates the raw string fields of a create-gathering request. The request carries strings (not
/// typed values) so that malformed input fails as a 400 validation error rather than a model-binding 500; the
/// validator uses these to report field-level errors, and the handler re-parses the now-known-valid input.
/// </summary>
public static class GatheringInputParser
{
    private static readonly LocalTimePattern[] TimePatterns =
    {
        LocalTimePattern.CreateWithInvariantCulture("HH:mm"),
        LocalTimePattern.CreateWithInvariantCulture("H:mm"),
    };

    private static readonly HashSet<string> WeekdayTokens =
        new(StringComparer.OrdinalIgnoreCase) { "MO", "TU", "WE", "TH", "FR", "SA", "SU" };

    public static bool TryParsePreset(string? value, out RecurrencePreset preset) =>
        TryParseNamedEnum(value, out preset);

    public static bool TryParseLocationType(string? value, out LocationType locationType) =>
        TryParseNamedEnum(value, out locationType);

    public static bool TryParseDate(string? value, out LocalDate date)
    {
        var result = LocalDatePattern.Iso.Parse(value ?? string.Empty);
        date = result.Success ? result.Value : default;
        return result.Success;
    }

    public static bool TryParseTime(string? value, out LocalTime time)
    {
        foreach (var pattern in TimePatterns)
        {
            var result = pattern.Parse(value ?? string.Empty);
            if (result.Success)
            {
                time = result.Value;
                return true;
            }
        }

        time = default;
        return false;
    }

    public static bool IsValidTimezone(string? ianaZoneId) =>
        !string.IsNullOrWhiteSpace(ianaZoneId) && DateTimeZoneProviders.Tzdb.GetZoneOrNull(ianaZoneId) is not null;

    public static bool IsValidByDay(string? byDay)
    {
        if (string.IsNullOrWhiteSpace(byDay))
        {
            return false;
        }

        var tokens = byDay.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return tokens.Length > 0 && Array.TrueForAll(tokens, WeekdayTokens.Contains);
    }

    // Accept enum names only (case-insensitive), never the numeric aliases Enum.TryParse would otherwise honour.
    private static bool TryParseNamedEnum<TEnum>(string? value, out TEnum result)
        where TEnum : struct, Enum
    {
        result = default;
        if (string.IsNullOrWhiteSpace(value) || char.IsDigit(value[0]) || value[0] == '-')
        {
            return false;
        }

        return Enum.TryParse(value, ignoreCase: true, out result) && Enum.IsDefined(result);
    }
}
