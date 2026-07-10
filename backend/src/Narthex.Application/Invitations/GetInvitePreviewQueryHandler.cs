using MediatR;
using Narthex.Application.Abstractions;

namespace Narthex.Application.Invitations;

/// <summary>
/// Hashes the presented token and looks it up cross-tenant via the system reader. A hit yields the group name
/// and schedule label; a miss (unknown, rotated, or inactive) yields null so the API returns the generic 404
/// that names no group (L2-009 c3/c4, L2-035).
/// </summary>
public sealed class GetInvitePreviewQueryHandler : IRequestHandler<GetInvitePreviewQuery, InvitePreview?>
{
    private readonly ISystemInviteReader _reader;
    private readonly IInviteTokenGenerator _tokenGenerator;

    public GetInvitePreviewQueryHandler(ISystemInviteReader reader, IInviteTokenGenerator tokenGenerator)
    {
        _reader = reader;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<InvitePreview?> Handle(GetInvitePreviewQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Token))
        {
            return null;
        }

        var tokenHash = _tokenGenerator.Hash(request.Token);
        var data = await _reader.FindActiveInviteAsync(tokenHash, cancellationToken);
        if (data is null)
        {
            return null;
        }

        return new InvitePreview(data.GroupName, InviteScheduleLabel.Format(data));
    }
}
