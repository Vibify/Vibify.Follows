using Vibify.Follows.Domain.Features.Users.Abstractions;
using Vibify.Follows.Domain.Tests.Features.Users.Utilities;

namespace Vibify.Follows.Domain.Tests.Integration.Features.Users.Utilities;

public abstract class BaseUserDomainCommandIntegrationTest : BaseUserWebCommandTest
{
	protected IUserCommandService UserService { get; }

	protected BaseUserDomainCommandIntegrationTest(FollowsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		UserService = ServiceScope.GetUserCommandService();
	}
}
