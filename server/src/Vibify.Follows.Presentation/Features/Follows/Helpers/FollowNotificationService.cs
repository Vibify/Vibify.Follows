using Microsoft.AspNetCore.SignalR;

using Vibify.Follows.Domain.Features.Follows.Abstractions;
using Vibify.Follows.Presentation.Features.Follows.Abstractions;

namespace Vibify.Follows.Presentation.Features.Follows.Helpers;

internal class FollowNotificationService : IFollowNotificationService
{
	private readonly IHubContext<FollowHub, IFollowHubClient> _hubContext;

	public FollowNotificationService(IHubContext<FollowHub, IFollowHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task AddedAsync(FollowAddedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.Follow.FollowerId, request.Follow.FollowingId]).Added(request);
	}

	public async Task DeletedAsync(FollowDeletedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.Follow.FollowerId, request.Follow.FollowingId]).Deleted(request);
	}
}
