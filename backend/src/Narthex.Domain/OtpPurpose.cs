namespace Narthex.Domain;

/// <summary>
/// Distinguishes the two OTP flows that share the challenge machinery: personal-email sign-in and
/// work-email workspace verification (L2-001, L2-004, L2-033).
/// </summary>
public enum OtpPurpose
{
    SignIn = 0,
    WorkspaceVerification = 1,
}
