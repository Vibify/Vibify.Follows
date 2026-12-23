using MassTransit;

using Microsoft.Extensions.Configuration;

using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Follows.Infrastructure.Features.Users.EventHandlers;
using Vibify.Follows.Infrastructure.Features.Users.Models.Options;
using Vibify.Identity.Events.Features.Users;

namespace Vibify.Follows.Infrastructure.Features.Common.Extensions;

public static class KafkaFactoryConfiguratorExtensions
{
	extension(IKafkaFactoryConfigurator kafkaConfigurator)
	{
		public IKafkaFactoryConfigurator MapUserEventHandler(IRiderRegistrationContext context, string prefix)
		{
			var consumerOptions = context
				.GetRequiredService<IConfiguration>()
				.GetOptions<UserEventHandlerOptions>(UserEventHandlerOptions.SectionName)
				.Consumers;

			kafkaConfigurator
				.MapEventHandler<UserAddedEventRequest, UserAddedEventHandler>(context, prefix, consumerOptions[EventUtilities.GetName<UserAddedEventRequest>()])
				.MapEventHandler<UserUpdatedEventRequest, UserUpdatedEventHandler>(context, prefix, consumerOptions[EventUtilities.GetName<UserUpdatedEventRequest>()])
				.MapEventHandler<UserDeletedEventRequest, UserDeletedEventHandler>(context, prefix, consumerOptions[EventUtilities.GetName<UserDeletedEventRequest>()]);

			return kafkaConfigurator;
		}
	}
}
