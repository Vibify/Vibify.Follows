using Vibify.Follows.Tests.Features.Common.Utilities;

namespace Vibify.Follows.Tests.Features.Follows.Utilities;

public abstract class BaseFollowWebQueryTest : BaseFollowWebTest
{
	protected BaseFollowWebQueryTest(FollowsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
