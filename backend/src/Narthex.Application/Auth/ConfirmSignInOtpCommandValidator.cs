using FluentValidation;

namespace Narthex.Application.Auth;

public sealed class ConfirmSignInOtpCommandValidator : AbstractValidator<ConfirmSignInOtpCommand>
{
    public ConfirmSignInOtpCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Code).NotEmpty().Matches(@"^\d{6}$");
    }
}
