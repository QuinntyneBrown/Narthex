namespace Narthex.Application.Groups;

/// <summary>
/// A discriminated result carrying either a value (on success) or an access outcome. Handlers return this so
/// the "did it work / not found / forbidden" decision is made server-side in one place, and the controller maps
/// it to the wire — a not-found is deliberately indistinguishable from a forbidden-by-nonmembership case
/// (L2-035). Used across the Groups, Invitations, and Memberships features of this vertical.
/// </summary>
public sealed class OperationResult<T>
{
    private OperationResult(OperationStatus status, T? value)
    {
        Status = status;
        Value = value;
    }

    public OperationStatus Status { get; }

    public T? Value { get; }

    public static OperationResult<T> Success(T value) => new(OperationStatus.Success, value);

    public static OperationResult<T> NotFound() => new(OperationStatus.NotFound, default);

    public static OperationResult<T> Forbidden() => new(OperationStatus.Forbidden, default);
}
