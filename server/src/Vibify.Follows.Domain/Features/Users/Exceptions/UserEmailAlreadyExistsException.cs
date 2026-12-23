using Vibify.Follows.Domain.Features.Users.Utilities;

namespace Vibify.Follows.Domain.Features.Users.Exceptions;

public class UserEmailAlreadyExistsException : ConflictException
{
	public UserEmailAlreadyExistsException(Email email)
		: base(UserExceptionErrorMessages.GetEmailAlreadyExistsMessage(email))
	{
	}
}
