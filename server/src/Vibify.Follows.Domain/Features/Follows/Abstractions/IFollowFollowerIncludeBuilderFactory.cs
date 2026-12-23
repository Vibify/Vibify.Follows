using Vibify.Follows.Domain.Features.Follows.Helpers;

namespace Vibify.Follows.Domain.Features.Follows.Abstractions;

public interface IFollowFollowerIncludeBuilderFactory
{
	public FollowFollowerIncludeBuilder Create();
}
