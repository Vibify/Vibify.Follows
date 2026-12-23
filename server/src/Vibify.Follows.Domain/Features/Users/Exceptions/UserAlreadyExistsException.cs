using Vibify.Follows.Domain.Features.Users.Utilities;

namespace Vibify.Follows.Domain.Features.Users.Exceptions;

public class UserAlreadyExistsException : ConflictException
{
	public UserAlreadyExistsException(UserId id)
		: base(UserExceptionErrorMessages.GetAlreadyExistsMessage(id))
	{
	}
}
