using Vibify.Follows.Presentation.Features.Users.Abstractions;

namespace Vibify.Follows.Presentation.Features.Follows.Models.Requests;

public record GetFollowByIdApiRequest(
	[FromRoute] string FollowerId,
	[FromRoute] string FollowingId,
	[UserIdFromClaim] string CurrentUserId) : ICurrentUserableApiRequest;
