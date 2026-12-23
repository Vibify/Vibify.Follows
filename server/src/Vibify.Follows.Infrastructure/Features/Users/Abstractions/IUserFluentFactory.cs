namespace Vibify.Follows.Infrastructure.Features.Users.Abstractions;

public interface IUserFluentFactory
{
	public IUserFluent Create(IAggregateFluent<User> fluent);
}
