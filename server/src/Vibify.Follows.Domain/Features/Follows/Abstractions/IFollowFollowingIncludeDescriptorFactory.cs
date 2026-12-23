namespace Vibify.Follows.Domain.Features.Follows.Abstractions;

public interface IFollowFollowingIncludeDescriptorFactory
{
	public FollowsIncludeDescriptor CreateFollower();
	public FollowsIncludeDescriptor CreateFollowing();
}
