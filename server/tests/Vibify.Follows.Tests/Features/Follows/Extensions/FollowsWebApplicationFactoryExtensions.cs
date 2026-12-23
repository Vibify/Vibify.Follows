using Vibify.Common.Tests.Features.Extensions;
using Vibify.Common.Tests.Features.Helpers;
using Vibify.Follows.Presentation.Features.Follows.Utilities;
using Vibify.Follows.Tests.Features.Common.Utilities;
using Vibify.Follows.Tests.Features.Follows.Abstractions;
using Vibify.Follows.Tests.Features.Follows.Helpers;

namespace Vibify.Follows.Tests.Features.Follows.Extensions;

public static class FollowsWebApplicationFactoryExtensions
{
	extension(FollowsWebApplicationFactory webApplicationFactory)
	{
		public IFollowNotificationClient CreateNotificationClient(UserId followingId)
		{
			var connection = webApplicationFactory.CreateHubConnection(followingId.Id, FollowRoutes.Hub);

			return new FollowNotificationClient(new NotificationClient(connection));
		}

		public IFollowEventClient CreateEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new FollowEventClient(eventClient);
		}
	}
}
