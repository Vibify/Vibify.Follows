using Vibify.Follows.Domain.Features.Follows.Helpers;

namespace Vibify.Follows.Domain.Features.Follows.Abstractions;

public interface IFollowIncludeBuilderFactory
{
	public FollowIncludeBuilder Create();
}
