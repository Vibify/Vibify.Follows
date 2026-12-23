using MassTransit;

using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Follows.Events.Features.Follows;

namespace Vibify.Follows.Infrastructure.Features.Follows.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapFollowEventProducer()
		{
			riderConfigurator
				.MapEventProducer<FollowAddedEventRequest>(message => message.Follow.GetKey())
				.MapEventProducer<FollowDeletedEventRequest>(message => message.Follow.GetKey());

			return riderConfigurator;
		}
	}
}
