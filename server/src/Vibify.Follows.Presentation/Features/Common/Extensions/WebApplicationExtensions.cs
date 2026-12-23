using Vibify.Common.Presentation.Features.AccessTokens.Extensions;
using Vibify.Common.Presentation.Features.Controllers.Extensions;
using Vibify.Common.Presentation.Features.Databases.Extensions;
using Vibify.Common.Presentation.Features.Exceptions.Extensions;
using Vibify.Follows.Presentation.Features.Follows.Extensions;

namespace Vibify.Follows.Presentation.Features.Common.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication UsePresentation()
		{
			return application
				.UseForwardedHeaderPolicies()
				.UseExceptions()
				.UseCorsPolicies()
				.UseAccessTokens()
				.UseRateLimiterPolicies()
				.MapApiControllers()
				.MapHealthCheckEndpoints()
				.MapFollowHub();
		}

		public async Task RunPresentationAsync(CancellationToken cancellationToken)
		{
			await application.UseDatabaseInitializerAsync(cancellationToken);

			await application.UseDatabaseSeederAsync(cancellationToken);

			await application.StartAsync(cancellationToken);

			await application.WaitForShutdownAsync(cancellationToken);
		}
	}
}
