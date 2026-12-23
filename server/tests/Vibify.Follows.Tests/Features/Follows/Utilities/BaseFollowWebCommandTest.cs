using Vibify.Follows.Tests.Features.Common.Utilities;

namespace Vibify.Follows.Tests.Features.Follows.Utilities;

public abstract class BaseFollowWebCommandTest : BaseFollowWebTest
{
	protected BaseFollowWebCommandTest(FollowsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
