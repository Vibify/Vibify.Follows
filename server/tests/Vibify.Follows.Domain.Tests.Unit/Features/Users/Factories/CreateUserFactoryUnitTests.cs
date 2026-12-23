using Vibify.Follows.Domain.Features.Users.Helpers;
using Vibify.Follows.Domain.Tests.Features.Users.Assertions;
using Vibify.Follows.Domain.Tests.Unit.Features.Users.Utilities;
using Vibify.Follows.Tests.Features.Users.Assertions;

namespace Vibify.Follows.Domain.Tests.Unit.Features.Users.Factories;

public class CreateUserFactoryUnitTests : BaseUserDomainCommandUnitTest
{
	private readonly UserFactory _factory;

	public CreateUserFactoryUnitTests()
	{
		_factory = new();
	}

	[Fact]
	public void Create_ShouldCreateUser_WhenRequestIsValid()
	{
		// Act
		var response = _factory.Create(
			FollowerId,
			Follower.FirstName,
			Follower.LastName,
			Follower.Name,
			Follower.Email,
			Follower.ProfileImageUrl,
			Follower.CreatedAtUtc,
			Follower.UpdatedAtUtc);

		// Assert
		response.ShouldSatisfy(Follower);
	}
}
