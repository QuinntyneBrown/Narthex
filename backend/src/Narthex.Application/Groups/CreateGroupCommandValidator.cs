using FluentValidation;

namespace Narthex.Application.Groups;

/// <summary>
/// Validates group creation server-side regardless of the client (L2-007 c4, L2-034): a non-blank name of at
/// most 100 characters and a valid IANA timezone. Error keys are camelCased to match the request fields.
/// </summary>
public sealed class CreateGroupCommandValidator : AbstractValidator<CreateGroupCommand>
{
    public CreateGroupCommandValidator()
    {
        RuleFor(x => x.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("A group name is required.")
            .MaximumLength(100).WithMessage("A group name must be 100 characters or fewer.")
            .OverridePropertyName("name");

        RuleFor(x => x.Timezone)
            .Must(IanaTimezone.IsValid).WithMessage("A valid IANA timezone is required.")
            .OverridePropertyName("timezone");
    }
}
