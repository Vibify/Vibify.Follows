using Vibify.Follows.Domain.Features.Follows.Abstractions;
using Vibify.Follows.Infrastructure.Features.Follows.Abstractions;
using Vibify.Follows.Tests.Features.Follows.Utilities;

namespace Vibify.Follows.Infrastructure.Tests.Unit.Features.Follows.Utilities;

public abstract class BaseFollowInfrastructureCommandUnitTest : BaseFollowCommandTest
{
	protected IFollowFluent Fluent { get; }

	protected IFollowCollection Collection { get; }

	protected IFollowCacheHandler CacheHandler { get; }

	protected IFollowIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseFollowInfrastructureCommandUnitTest()
	{
		Fluent = FollowInfrastructureMockFactory.CreateFluent();
		Collection = FollowInfrastructureMockFactory.CreateCollection();
		CacheHandler = FollowInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = FollowMockFactory.CreateIncludeBuilderFactory();
	}
}
