using Vibify.Follows.Presentation.Features.Follows.Models.Bodies;

namespace Vibify.Follows.Presentation.Features.Follows.Models.Requests;

public record AddFollowApiRequest(
	[UserIdFromClaim] string FollowerId,
	[FromBody] AddFollowApiBody Body
);
