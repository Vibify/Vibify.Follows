using Vibify.Follows.Application.Features.Common.Extensions;
using Vibify.Follows.Domain.Features.Follows.Abstractions;
using Vibify.Follows.Tests.Features.Follows.Utilities;

namespace Vibify.Follows.Application.Tests.Unit.Features.Follows.Utilities;

public abstract class BaseFollowApplicationQueryUnitTest : BaseFollowQueryTest
{
	protected IApplicationMapper Mapper { get; }

	protected IFollowQueryService Service { get; }

	protected BaseFollowApplicationQueryUnitTest()
	{
		Mapper = MockFactory.CreateMapper(FollowsApplicationReference.Assembly);
		Service = FollowApplicationMockFactory.CreateQueryService();
	}
}
