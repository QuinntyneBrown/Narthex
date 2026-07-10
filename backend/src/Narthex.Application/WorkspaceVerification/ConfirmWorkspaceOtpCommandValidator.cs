using FluentValidation;

namespace Narthex.Application.WorkspaceVerification;

public sealed class ConfirmWorkspaceOtpCommandValidator : AbstractValidator<ConfirmWorkspaceOtpCommand>
{
    public ConfirmWorkspaceOtpCommandValidator()
    {
        RuleFor(x => x.WorkEmail).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Code).NotEmpty().Matches(@"^\d{6}$");
    }
}
