using MediatR;

namespace Narthex.Application.Account;

/// <summary>Returns the current user's profile (L2-003 c4).</summary>
public sealed record GetUserProfileQuery : IRequest<UserProfileDto>;
