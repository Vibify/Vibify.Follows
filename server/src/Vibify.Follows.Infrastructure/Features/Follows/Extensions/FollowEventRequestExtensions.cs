using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Follows.Events.Features.Follows;

namespace Vibify.Follows.Infrastructure.Features.Follows.Extensions;

public static class FollowEventRequestExtensions
{
	extension(FollowEventRequest follow)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(follow.FollowerId, follow.FollowingId);
		}
	}
}
