namespace Narthex.Api.Contracts;

/// <summary>Body of POST /api/auth/otp/confirm.</summary>
public sealed record ConfirmOtpRequest(string Email, string Code);
