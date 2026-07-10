using FluentValidation;
using NodaTime;

namespace Narthex.Application.Account;

public sealed class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.NotificationEmail).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Timezone).NotEmpty()
            .Must(BeValidIanaTimezone).WithMessage("'{PropertyName}' must be a valid IANA timezone.");
    }

    private static bool BeValidIanaTimezone(string timezone) =>
        DateTimeZoneProviders.Tzdb.GetZoneOrNull(timezone) is not null;
}
