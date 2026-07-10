namespace Narthex.Application.Invitations;

/// <summary>
/// Builds the shareable invite URL for a raw token (e.g. <c>{base}/invite/{token}</c>). The base address is an
/// infrastructure/config concern, kept out of handlers so they deal only in tokens.
/// </summary>
public interface IInviteUrlFactory
{
    string Create(string token);
}
