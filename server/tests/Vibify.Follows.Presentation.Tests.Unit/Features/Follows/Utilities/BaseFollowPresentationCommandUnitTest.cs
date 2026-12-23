using Vibify.Follows.Presentation.Features.Common.Extensions;
using Vibify.Follows.Tests.Features.Follows.Utilities;

namespace Vibify.Follows.Presentation.Tests.Unit.Features.Follows.Utilities;

public abstract class BaseFollowPresentationCommandUnitTest : BaseFollowCommandTest
{
	protected IApplicationSender Sender { get; }

	protected IApplicationMapper Mapper { get; }

	protected BaseFollowPresentationCommandUnitTest()
	{
		Sender = MockFactory.CreateApplicationSender();
		Mapper = MockFactory.CreateMapper(FollowsPresentationReference.Assembly);
	}
}
