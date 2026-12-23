using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Follows.Domain.Features.Follows.Extensions;
using Vibify.Follows.Domain.Features.Users.Extensions;

namespace Vibify.Follows.Domain.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddDomain()
		{
			serviceCollection
				.AddUserServices()
				.AddFollowServices();

			serviceCollection
				.AddMappers(FollowsDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddValidations(FollowsDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddServicesWithMatchingInterfaces(FollowsDomainReference.Assembly);

			return serviceCollection;
		}
	}
}
