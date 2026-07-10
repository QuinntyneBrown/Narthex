namespace Narthex.Application.Common.Exceptions;

/// <summary>
/// A state conflict — e.g. a work address already verified by a different account (L2-006 c2). The message is
/// generic and never discloses which account holds the resource. Maps to 409.
/// </summary>
public sealed class ConflictException : AppException
{
    public ConflictException(string message)
        : base(409, message)
    {
    }
}
