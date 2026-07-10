using FluentValidation;
using NodaTime;

namespace Narthex.Application.Account;

public sealed class CompleteProfileCommandValidator : AbstractValidator<CompleteProfileCommand>
{
    public CompleteProfileCommandValidator()
    {
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.NotificationEmail).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Timezone).NotEmpty()
            .Must(BeValidIanaTimezone).WithMessage("'{PropertyName}' must be a valid IANA timezone.");

        // Consent must be affirmatively given; nothing persists otherwise (L2-027 c1).
        RuleFor(x => x.ConsentAccepted).Equal(true).WithMessage("Consent is required to continue.");
        RuleFor(x => x.ConsentVersion).NotEmpty().MaximumLength(64);
    }

    private static bool BeValidIanaTimezone(string timezone) =>
        DateTimeZoneProviders.Tzdb.GetZoneOrNull(timezone) is not null;
}
