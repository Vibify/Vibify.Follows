using Vibify.Follows.Application.Features.Follows.Models;
using Vibify.Follows.Domain.Features.Follows.Models.Responses;
using Vibify.Follows.Domain.Features.Follows.Models.ValueObjects;

namespace Vibify.Follows.Application.Tests.Features.Follows.Utilities;

public static class FollowSetups
{
	extension(IServiceScope serviceScope)
	{
		internal async Task<Follow?> GetByIdAsync(
		FollowIdCommandResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new FollowId(
							   new(id.FollowerId),
							   new(id.FollowingId)),
				cancellationToken);
		}

		public async Task<Follow?> GetByIdAsync(
		AddFollowCommandResponse response,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<FollowResponse?> GetCacheByIdAsync(
			GetFollowByIdQueryRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new FollowId(new UserId(request.FollowerId), new UserId(request.FollowingId)), new UserId(request.CurrentUserId), cancellationToken);
		}
	}
}
