using Vibify.Common.Tests.Features.DataAttributes.Strings.InvalidEmail;

namespace Vibify.Follows.Tests.Features.Users.DataAttributes.Email;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserEmailInvalidWithMessageDataAttribute : InvalidEmailStringWithMessageDataAttribute
{
}
