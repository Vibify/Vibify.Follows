using Vibify.Common.Application.Features.Common.Extensions;
using Vibify.Common.Application.Features.Requests.Extensions;
using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Follows.Application.Features.Follows.Extensions;

namespace Vibify.Follows.Application.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddApplication()
		{
			serviceCollection
				.AddUserServices()
				.AddFollowServices();

			serviceCollection
				.AddRequests(FollowsApplicationReference.Assembly)
				.AddMappers(FollowsApplicationReference.Assembly, CommonApplicationReference.Assembly)
				.AddValidations(FollowsApplicationReference.Assembly);

			return serviceCollection;
		}
	}
}
