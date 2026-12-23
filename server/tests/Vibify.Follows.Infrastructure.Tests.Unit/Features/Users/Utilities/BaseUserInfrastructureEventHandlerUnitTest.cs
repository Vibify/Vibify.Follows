using Vibify.Common.Application.Features.Requests.Abstractions;
using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Follows.Infrastructure.Features.Common.Extensions;
using Vibify.Follows.Tests.Features.Users.Utilities;

namespace Vibify.Follows.Infrastructure.Tests.Unit.Features.Users.Utilities;

public abstract class BaseUserInfrastructureEventHandlerUnitTest : BaseUserCommandTest
{
	protected IApplicationSender Sender { get; }

	protected IApplicationMapper Mapper { get; }

	protected BaseUserInfrastructureEventHandlerUnitTest()
	{
		Sender = MockFactory.CreateApplicationSender();
		Mapper = MockFactory.CreateMapper(FollowsInfrastructureReference.Assembly);
	}
}
