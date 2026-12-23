using Vibify.Follows.Domain.Features.Users.Helpers;

namespace Vibify.Follows.Domain.Features.Users.Abstractions;

public interface IFollowerIncludeBuilderFactory
{
	public FollowerIncludeBuilder Create();
}
