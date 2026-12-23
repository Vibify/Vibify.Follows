using Vibify.Follows.Tests.Features.Common.Utilities;

namespace Vibify.Follows.Tests.Features.Users.Utilities;

public abstract class BaseUserWebCommandTest : BaseUserWebTest
{
	protected BaseUserWebCommandTest(FollowsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
