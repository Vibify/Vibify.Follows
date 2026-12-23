using Vibify.Follows.Domain.Features.Users.Abstractions;
using Vibify.Follows.Infrastructure.Features.Users.Abstractions;
using Vibify.Follows.Tests.Features.Users.Utilities;

namespace Vibify.Follows.Infrastructure.Tests.Unit.Features.Users.Utilities;

public abstract class BaseUserInfrastructureCommandUnitTest : BaseUserCommandTest
{
	protected IUserFluent Fluent { get; }

	protected IUserCollection Collection { get; }

	protected IUserCacheHandler CacheHandler { get; }

	protected IUserIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseUserInfrastructureCommandUnitTest()
	{
		Fluent = UserInfrastructureMockFactory.CreateFluent();
		Collection = UserInfrastructureMockFactory.CreateCollection();
		CacheHandler = UserInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = UserMockFactory.CreateIncludeBuilderFactory();
	}
}
