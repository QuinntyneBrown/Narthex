namespace Narthex.Api.Contracts;

/// <summary>Body of POST /api/auth/otp.</summary>
public sealed record RequestOtpRequest(string Email);
