using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Follows.Domain.Features.Common.Extensions;
using Vibify.Follows.Domain.Features.Follows.Abstractions;
using Vibify.Follows.Domain.Features.Users.Abstractions;
using Vibify.Follows.Tests.Features.Follows.Utilities;

namespace Vibify.Follows.Domain.Tests.Unit.Features.Follows.Utilities;

public abstract class BaseFollowDomainCommandUnitTest : BaseFollowCommandTest
{
	protected IFollowFactory Factory { get; }

	protected IApplicationMapper Mapper { get; }

	protected IEventPublisher EventPublisher { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IFollowCommandRepository Repository { get; }

	protected IUserCommandRepository UserRepository { get; }

	protected IFollowNotificationService NotificationService { get; }

	protected IFollowIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseFollowDomainCommandUnitTest()
	{
		Factory = FollowDomainMockFactory.CreateFactory();
		Mapper = MockFactory.CreateMapper(FollowsDomainReference.Assembly);
		EventPublisher = DomainMockFactory.CreateEventPublisher();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		Repository = FollowDomainMockFactory.CreateCommandRepository();
		UserRepository = UserDomainMockFactory.CreateCommandRepository();
		NotificationService = FollowDomainMockFactory.CreateNotificationService();
		IncludeBuilderFactory = FollowMockFactory.CreateIncludeBuilderFactory();
	}
}
