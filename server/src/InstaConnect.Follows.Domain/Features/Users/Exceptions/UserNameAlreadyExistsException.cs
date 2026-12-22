using InstaConnect.Follows.Domain.Features.Users.Utilities;

namespace InstaConnect.Follows.Domain.Features.Users.Exceptions;

public class UserNameAlreadyExistsException : ConflictException
{
	public UserNameAlreadyExistsException(Name name)
		: base(UserExceptionErrorMessages.GetNameAlreadyExistsMessage(name))
	{
	}
}
