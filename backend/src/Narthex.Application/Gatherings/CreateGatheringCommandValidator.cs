using FluentValidation;
using Narthex.Application.Abstractions;
using Narthex.Domain;

namespace Narthex.Application.Gatherings;

/// <summary>
/// Validates a create-gathering request server-side regardless of the client (L2-034). Enforces the recurrence
/// rules (valid preset; ByDay for WeeklyOn; a supported RRULE for Custom, L2-014 c5), a parseable first date,
/// wall-clock start time and IANA zone, a positive duration, a valid location type, and the meeting-URL rule:
/// an <c>https://</c> URL is required for Virtual and Hybrid and not required for InPerson (L2-014 c3/c4).
/// </summary>
public sealed class CreateGatheringCommandValidator : AbstractValidator<CreateGatheringCommand>
{
    public CreateGatheringCommandValidator(IRruleExpander rruleExpander)
    {
        RuleFor(x => x.Title).MaximumLength(200);

        RuleFor(x => x.RecurrencePreset)
            .Must(value => GatheringInputParser.TryParsePreset(value, out _))
            .WithMessage("Recurrence preset must be one of Weekdays, MonWedFri, WeeklyOn, or Custom.");

        When(IsPreset(RecurrencePreset.WeeklyOn), () =>
            RuleFor(x => x.ByDay)
                .Must(GatheringInputParser.IsValidByDay)
                .WithMessage("ByDay must be a comma-separated list of RFC 5545 weekday codes (MO,TU,WE,TH,FR,SA,SU)."));

        When(IsPreset(RecurrencePreset.Custom), () =>
            RuleFor(x => x.Rrule)
                .NotEmpty().WithMessage("A custom recurrence requires an RRULE.")
                .Must(rrule => rruleExpander.IsValid(rrule ?? string.Empty))
                .WithMessage("The RRULE is invalid or unsupported."));

        RuleFor(x => x.FirstDate)
            .Must(value => GatheringInputParser.TryParseDate(value, out _))
            .WithMessage("First date must be an ISO date (yyyy-MM-dd).");

        RuleFor(x => x.StartTimeLocal)
            .Must(value => GatheringInputParser.TryParseTime(value, out _))
            .WithMessage("Start time must be a 24-hour wall-clock time (HH:mm).");

        RuleFor(x => x.Timezone)
            .Must(GatheringInputParser.IsValidTimezone)
            .When(x => !string.IsNullOrWhiteSpace(x.Timezone))
            .WithMessage("Timezone must be a valid IANA zone identifier.");

        RuleFor(x => x.DurationMinutes)
            .InclusiveBetween(1, 1440)
            .WithMessage("Duration must be between 1 and 1440 minutes.");

        RuleFor(x => x.LocationType)
            .Must(value => GatheringInputParser.TryParseLocationType(value, out _))
            .WithMessage("Location type must be one of InPerson, Virtual, or Hybrid.");

        RuleFor(x => x.Room).MaximumLength(200);
        RuleFor(x => x.MeetingUrl).MaximumLength(2048);

        When(RequiresMeetingUrl, () =>
            RuleFor(x => x.MeetingUrl)
                .NotEmpty().WithMessage("A meeting URL is required for Virtual and Hybrid gatherings.")
                .Must(BeHttpsUrl).WithMessage("The meeting URL must be an https:// URL."));
    }

    private static Func<CreateGatheringCommand, bool> IsPreset(RecurrencePreset preset) =>
        command => GatheringInputParser.TryParsePreset(command.RecurrencePreset, out var parsed) && parsed == preset;

    private static bool RequiresMeetingUrl(CreateGatheringCommand command) =>
        GatheringInputParser.TryParseLocationType(command.LocationType, out var location)
        && location != LocationType.InPerson;

    private static bool BeHttpsUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps;
}
