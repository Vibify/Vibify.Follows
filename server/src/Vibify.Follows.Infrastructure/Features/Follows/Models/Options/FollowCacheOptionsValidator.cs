using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Follows.Infrastructure.Features.Follows.Models.Options;

public class FollowCacheOptionsValidator : AbstractValidator<FollowCacheOptions>
{
	public FollowCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
