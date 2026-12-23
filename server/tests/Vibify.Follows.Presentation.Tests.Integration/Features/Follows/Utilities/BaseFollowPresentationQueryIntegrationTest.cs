using Vibify.Follows.Presentation.Features.Follows.Controllers.v1;
using Vibify.Follows.Presentation.Tests.Features.Follows.Utilities;

namespace Vibify.Follows.Presentation.Tests.Integration.Features.Follows.Utilities;

public abstract class BaseFollowPresentationQueryIntegrationTest : BaseFollowWebQueryTest
{
	protected FollowQueryController Controller { get; }

	protected FollowingFollowQueryController FollowingController { get; }

	protected BaseFollowPresentationQueryIntegrationTest(FollowsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetFollowQueryController();
		FollowingController = ServiceScope.GetFollowingFollowQueryController();
	}
}
