using Vibify.Follows.Domain.Features.Follows.Abstractions;
using Vibify.Follows.Domain.Features.Users.Abstractions;
using Vibify.Follows.Tests.Features.Follows.Utilities;

namespace Vibify.Follows.Domain.Tests.Unit.Features.Follows.Utilities;

public abstract class BaseFollowDomainQueryUnitTest : BaseFollowQueryTest
{
	protected IFollowQueryRepository Repository { get; }

	protected IUserQueryRepository UserRepository { get; }

	internal IFollowCollectionResponseFactory CollectionResponseFactory { get; }

	protected BaseFollowDomainQueryUnitTest()
	{
		Repository = FollowDomainMockFactory.CreateQueryRepository();
		UserRepository = UserDomainMockFactory.CreateQueryRepository();
		CollectionResponseFactory = FollowDomainMockFactory.CreateCollectionResponseFactory();
	}
}
