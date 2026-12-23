using Vibify.Follows.Domain.Features.Follows.Helpers;

namespace Vibify.Follows.Domain.Features.Follows.Abstractions;

public interface IFollowFollowingIncludeBuilderFactory
{
	public FollowFollowingIncludeBuilder Create();
}
