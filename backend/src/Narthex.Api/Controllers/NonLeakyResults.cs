using Microsoft.AspNetCore.Mvc;
using Narthex.Application.Groups;

namespace Narthex.Api.Controllers;

/// <summary>
/// Builds the generic, non-leaky results the groups vertical returns. A "not available" 404 is identical whether
/// the resource is nonexistent, in another workspace, or one the caller was removed from, so a probe cannot tell
/// them apart (L2-035); a 403 is for a member who lacks the required role. Both use the frozen
/// <c>{ correlationId, message }</c> envelope. Kept in one place so every endpoint answers identically.
/// </summary>
internal static class NonLeakyResults
{
    public const string UnavailableMessage = "This page isn't available.";

    public const string ForbiddenMessage = "You don't have permission to do that.";

    public static IActionResult NotAvailable(HttpContext context) =>
        new NotFoundObjectResult(new { correlationId = context.TraceIdentifier, message = UnavailableMessage });

    public static IActionResult Forbidden(HttpContext context) =>
        new ObjectResult(new { correlationId = context.TraceIdentifier, message = ForbiddenMessage })
        {
            StatusCode = StatusCodes.Status403Forbidden,
        };

    /// <summary>Maps a handler outcome to the wire: success → 200 with the value, forbidden → 403, anything else → the generic 404.</summary>
    public static IActionResult ToActionResult<T>(OperationResult<T> result, HttpContext context) =>
        result.Status switch
        {
            OperationStatus.Success => new OkObjectResult(result.Value),
            OperationStatus.Forbidden => Forbidden(context),
            _ => NotAvailable(context),
        };
}
