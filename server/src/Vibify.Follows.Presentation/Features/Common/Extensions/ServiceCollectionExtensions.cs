using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Common.Presentation.Features.Common.Extensions;
using Vibify.Common.Presentation.Features.Common.Models;
using Vibify.Common.Presentation.Features.Controllers.Extensions;
using Vibify.Common.Presentation.Features.Exceptions.Extensions;
using Vibify.Follows.Presentation.Features.Follows.Extensions;
using Vibify.Follows.Presentation.Features.Users.Extensions;

namespace Vibify.Follows.Presentation.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddPresentation(IConfiguration configuration)
		{
			serviceCollection
				.AddUserServices()
				.AddFollowServices();

			serviceCollection
				.AddValidatedOptions<MainOptions>(MainOptions.SectionName)
				.AddServicesWithMatchingInterfaces(FollowsPresentationReference.Assembly)
				.AddApiControllers()
				.AddMappers(FollowsPresentationReference.Assembly, CommonPresentationReference.Assembly)
				.AddValidations(FollowsPresentationReference.Assembly, CommonPresentationReference.Assembly)
				.AddAuthorizationPolicies()
				.AddCorsPolicies(configuration)
				.AddRateLimiterPolicies(configuration)
				.AddExceptions();

			return serviceCollection;
		}
	}
}
