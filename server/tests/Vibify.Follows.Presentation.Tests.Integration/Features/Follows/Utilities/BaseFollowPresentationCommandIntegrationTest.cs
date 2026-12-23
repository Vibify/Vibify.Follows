using Vibify.Follows.Presentation.Features.Follows.Controllers.v1;
using Vibify.Follows.Presentation.Tests.Features.Follows.Utilities;
using Vibify.Follows.Tests.Features.Follows.Abstractions;
using Vibify.Follows.Tests.Features.Follows.Extensions;

namespace Vibify.Follows.Presentation.Tests.Integration.Features.Follows.Utilities;

public abstract class BaseFollowPresentationCommandIntegrationTest : BaseFollowWebCommandTest
{
	protected FollowCommandController Controller { get; }

	protected IFollowEventClient EventClient { get; }

	protected IFollowNotificationClient NotificationClient { get; }

	protected BaseFollowPresentationCommandIntegrationTest(FollowsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetFollowCommandController();
		EventClient = webApplicationFactory.CreateEventClient();
		NotificationClient = webApplicationFactory.CreateNotificationClient(FollowingId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await EventClient.StartAsync(CancellationToken);
		await NotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await EventClient.StopAsync(CancellationToken);
		await NotificationClient.StopAsync(CancellationToken);
	}
}
