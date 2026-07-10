using FluentValidation;

namespace Narthex.Application.Auth;

public sealed class RequestSignInOtpCommandValidator : AbstractValidator<RequestSignInOtpCommand>
{
    public RequestSignInOtpCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(320);
    }
}
