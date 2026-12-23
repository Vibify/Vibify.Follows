namespace Vibify.Follows.Application.Features.Users.Abstractions;

public interface ICurrentUserableQueryRequest
{
	public string CurrentUserId { get; }
}
