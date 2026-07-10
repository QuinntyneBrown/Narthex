using FluentValidation;

namespace Narthex.Application.Groups;

/// <summary>Validates group updates the same way as creation: non-blank name ≤ 100 chars and a valid IANA timezone (L2-034).</summary>
public sealed class UpdateGroupCommandValidator : AbstractValidator<UpdateGroupCommand>
{
    public UpdateGroupCommandValidator()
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
