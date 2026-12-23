using Vibify.Follows.Presentation.Features.Follows.Utilities;
using Vibify.Follows.Presentation.Features.Users.Abstractions;
using Vibify.Follows.Presentation.Features.Users.Utilities;

namespace Vibify.Follows.Presentation.Features.Follows.Models.Requests;

public record GetAllFollowsForFollowingApiRequest(
	[FromRoute] string FollowingId,
	[UserIdFromClaim] string CurrentUserId,
	[FromQuery] string FollowerName = UserDefaultValues.Name,
	[FromQuery] CommonSortOrder SortOrder = CommonDefaultValues.SortOrder,
	[FromQuery] FollowsForFollowingSortTerm SortTerm = FollowDefaultValues.ByFollowingSortTerm,
	[FromQuery] int Page = FollowDefaultValues.Page,
	[FromQuery] int PageSize = FollowDefaultValues.PageSize) : ISortableApiRequest<FollowsForFollowingSortTerm>, IPaginatableApiRequest, ICurrentUserableApiRequest;
