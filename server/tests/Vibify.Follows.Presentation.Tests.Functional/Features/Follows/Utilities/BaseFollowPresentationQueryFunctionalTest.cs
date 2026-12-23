using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;
using Vibify.Follows.Presentation.Tests.Features.Follows.Abstractions;
using Vibify.Follows.Presentation.Tests.Features.Follows.Extensions;

namespace Vibify.Follows.Presentation.Tests.Functional.Features.Follows.Utilities;

public abstract class BaseFollowPresentationQueryFunctionalTest : BaseFollowWebQueryTest
{
	protected IFollowApiClient ApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseFollowPresentationQueryFunctionalTest(FollowsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		ApiClient = webApplicationFactory.CreateApiClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
	}
}
