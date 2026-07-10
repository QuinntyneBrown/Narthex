using FluentValidation;

namespace Narthex.Application.WorkspaceVerification;

public sealed class RequestWorkspaceOtpCommandValidator : AbstractValidator<RequestWorkspaceOtpCommand>
{
    public RequestWorkspaceOtpCommandValidator()
    {
        RuleFor(x => x.WorkEmail).NotEmpty().EmailAddress().MaximumLength(320);
    }
}
