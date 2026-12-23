using Vibify.Follows.Application.Features.Common.Extensions;
using Vibify.Follows.Application.Tests.Features.Users.Utilities;
using Vibify.Follows.Domain.Features.Users.Abstractions;
using Vibify.Follows.Tests.Features.Users.Utilities;

namespace Vibify.Follows.Application.Tests.Unit.Features.Users.Utilities;

public abstract class BaseUserApplicationCommandUnitTest : BaseUserCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IUserCommandService UserService { get; }

	protected BaseUserApplicationCommandUnitTest()
	{
		Mapper = MockFactory.CreateMapper(FollowsApplicationReference.Assembly);
		UserService = UserApplicationMockFactory.CreateCommandService();
	}
}
