using Vibify.Follows.Application.Features.Users.Abstractions;

namespace Vibify.Follows.Application.Features.Follows.Queries.GetById;

public record GetFollowByIdQueryRequest(
	string FollowerId,
	string FollowingId,
	string CurrentUserId) : IQueryRequest<GetFollowByIdQueryResponse>, ICurrentUserableQueryRequest;
