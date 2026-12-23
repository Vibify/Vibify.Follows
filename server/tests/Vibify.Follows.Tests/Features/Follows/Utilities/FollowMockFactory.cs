using Vibify.Follows.Domain.Features.Follows.Abstractions;
using Vibify.Follows.Domain.Features.Follows.Helpers;

namespace Vibify.Follows.Tests.Features.Follows.Utilities;

public static class FollowMockFactory
{
	public static IFollowIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new FollowIncludeBuilderFactory(new FollowIncludeDescriptorFactory());
	}
}
