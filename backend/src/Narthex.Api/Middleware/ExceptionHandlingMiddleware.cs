using System.Globalization;
using System.Text.Json;
using FluentValidation;
using Narthex.Application.Common.Exceptions;

namespace Narthex.Api.Middleware;

/// <summary>
/// Terminal error handler. Validation failures become a 400 with a field-level error structure; every other
/// unhandled exception becomes a generic 500 carrying only a correlation id — never a stack trace, SQL,
/// tenant identifier, or address (L2-035). The full exception is logged server-side against the same
/// correlation id.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException validationException)
        {
            await WriteValidationProblemAsync(context, validationException);
        }
        catch (AppException appException)
        {
            await WriteAppExceptionAsync(context, appException);
        }
        catch (Exception exception)
        {
            var correlationId = context.TraceIdentifier;
            _logger.LogError(exception, "Unhandled exception. CorrelationId={CorrelationId}", correlationId);
            await WriteProblemAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.",
                correlationId);
        }
    }

    private static async Task WriteValidationProblemAsync(HttpContext context, ValidationException exception)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        var errors = exception.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";

        // Envelope frozen in docs/api-contract.md: { correlationId, message, errors }.
        var payload = new
        {
            correlationId = context.TraceIdentifier,
            message = "One or more validation errors occurred.",
            errors,
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, SerializerOptions));
    }

    private static async Task WriteAppExceptionAsync(HttpContext context, AppException exception)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = exception.StatusCode;
        context.Response.ContentType = "application/json";

        if (exception is TooManyRequestsException tooManyRequests)
        {
            context.Response.Headers.RetryAfter =
                tooManyRequests.RetryAfterSeconds.ToString(CultureInfo.InvariantCulture);
        }

        var payload = new
        {
            correlationId = context.TraceIdentifier,
            message = exception.Message,
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, SerializerOptions));
    }

    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string message, string correlationId)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        // Envelope frozen in docs/api-contract.md: { correlationId, message }.
        var payload = new
        {
            correlationId,
            message,
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, SerializerOptions));
    }
}
