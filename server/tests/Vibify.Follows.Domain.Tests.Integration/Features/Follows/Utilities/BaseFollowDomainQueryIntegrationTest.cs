using Vibify.Follows.Domain.Features.Follows.Abstractions;
using Vibify.Follows.Domain.Tests.Features.Follows.Utilities;

namespace Vibify.Follows.Domain.Tests.Integration.Features.Follows.Utilities;

public abstract class BaseFollowDomainQueryIntegrationTest : BaseFollowWebQueryTest
{
	protected IFollowQueryService Service { get; }

	protected BaseFollowDomainQueryIntegrationTest(FollowsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Service = ServiceScope.GetFollowQueryService();
	}
}
