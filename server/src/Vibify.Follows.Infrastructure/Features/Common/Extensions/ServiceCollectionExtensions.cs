using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Common.Infrastructure.Features.AccessTokens.Extensions;
using Vibify.Common.Infrastructure.Features.Caches.Extensions;
using Vibify.Common.Infrastructure.Features.Common.Extensions;
using Vibify.Common.Infrastructure.Features.DateTimes.Extensions;
using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Common.Infrastructure.Features.Guids.Extensions;
using Vibify.Common.Infrastructure.Features.Hubs.Extensions;
using Vibify.Common.Infrastructure.Features.Jsons.Extensions;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Extensions;
using Vibify.Common.Infrastructure.Features.Telemetries.Extensions;
using Vibify.Follows.Infrastructure.Features.Common.Utilities;
using Vibify.Follows.Infrastructure.Features.Follows.Extensions;
using Vibify.Follows.Infrastructure.Features.Users.Extensions;

namespace Vibify.Follows.Infrastructure.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddInfrastructure(
			IConfiguration configuration,
			IWebHostEnvironment webHostEnvironment)
		{
			serviceCollection.AddServicesWithMatchingInterfaces(FollowsInfrastructureReference.Assembly);

			serviceCollection
				.AddUserServices()
				.AddFollowServices();

			serviceCollection
				.AddTelemetries(configuration, webHostEnvironment)
				.AddMappers(FollowsInfrastructureReference.Assembly)
				.AddValidations(FollowsInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddDatabases(configuration, FollowsInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddEvents(configuration, riderConfigurator => riderConfigurator.MapFollowEventProducer(), (context, kafkaConfigurator) => kafkaConfigurator.MapUserEventHandler(context, FollowsEventHandlerUtilities.Prefix), FollowsInfrastructureReference.Assembly)
				.AddOutboxEvents()
				.AddAccessTokens(configuration)
				.AddCaches(configuration)
				.AddHubs(configuration)
				.AddJsons()
				.AddGuids()
				.AddDateTimes();

			return serviceCollection;
		}
	}
}
