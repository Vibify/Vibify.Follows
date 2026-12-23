using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Common.Infrastructure.Tests.Features.Utilities;
using Vibify.Follows.Infrastructure.Tests.Features.Users.Abstractions;
using Vibify.Follows.Infrastructure.Tests.Features.Users.Extensions;
using Vibify.Follows.Tests.Features.Common.Utilities;
using Vibify.Follows.Tests.Features.Users.Utilities;

namespace Vibify.Follows.Infrastructure.Tests.Functional.Features.Users.Utilities;

public abstract class BaseUserInfrastructureCommandFunctionalTest : BaseUserWebCommandTest
{
	protected IUserEventClient UserEventClient { get; }

	protected IEventPublisher EventPublisher { get; }

	protected BaseUserInfrastructureCommandFunctionalTest(FollowsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		UserEventClient = webApplicationFactory.CreateUserEventClient();
		EventPublisher = ServiceScope.GetEventPublisher();
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await UserEventClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await UserEventClient.StopAsync(CancellationToken);
	}
}
