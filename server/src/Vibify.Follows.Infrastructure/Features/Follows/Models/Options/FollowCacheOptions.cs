using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Follows.Infrastructure.Features.Follows.Models.Options;

public record FollowCacheOptions(
	IDictionary<string, TimeSpan> Expirations) : IApplicationOptions
{
	public const string SectionName = "FollowCacheConfiguration";
}
