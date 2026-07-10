namespace Narthex.Application.Common.Exceptions;

/// <summary>
/// Base for application errors that carry an intended HTTP status. The API's exception middleware maps any
/// <see cref="AppException"/> to its <see cref="StatusCode"/> with the generic error envelope, so no internals
/// leak (L2-035). Other verticals extend this (e.g. not-found → 404, forbidden → 403).
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(int statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}
