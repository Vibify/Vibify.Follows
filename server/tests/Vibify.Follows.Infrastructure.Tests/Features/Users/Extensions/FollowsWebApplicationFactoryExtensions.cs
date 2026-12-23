using Vibify.Follows.Infrastructure.Tests.Features.Users.Abstractions;
using Vibify.Follows.Infrastructure.Tests.Features.Users.Helpers;
using Vibify.Follows.Tests.Features.Common.Utilities;

namespace Vibify.Follows.Infrastructure.Tests.Features.Users.Extensions;

public static class FollowsWebApplicationFactoryExtensions
{
	extension(FollowsWebApplicationFactory webApplicationFactory)
	{
		public IUserEventClient CreateUserEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new UserEventClient(eventClient);
		}
	}
}
