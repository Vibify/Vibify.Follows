using Vibify.Follows.Domain.Features.Users.Helpers;

namespace Vibify.Follows.Domain.Features.Users.Abstractions;

public interface IUserIncludeBuilderFactory
{
	public UserIncludeBuilder Create();
}
