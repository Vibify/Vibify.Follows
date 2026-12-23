using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Follows.Presentation.Tests.Features.Follows.Abstractions;
using Vibify.Follows.Presentation.Tests.Features.Follows.Helpers;
using Vibify.Follows.Tests.Features.Common.Utilities;

namespace Vibify.Follows.Presentation.Tests.Features.Follows.Extensions;

public static class FollowsWebApplicationFactoryExtensions
{
	extension(FollowsWebApplicationFactory webApplicationFactory)
	{
		public IFollowApiClient CreateApiClient()
		{
			return new FollowApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
