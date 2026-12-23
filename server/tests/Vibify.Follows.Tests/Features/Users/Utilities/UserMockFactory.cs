using Vibify.Follows.Domain.Features.Users.Abstractions;
using Vibify.Follows.Domain.Features.Users.Helpers;

namespace Vibify.Follows.Tests.Features.Users.Utilities;

public static class UserMockFactory
{
	public static IUserIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new UserIncludeBuilderFactory(new UserIncludeDescriptorFactory());
	}
}
