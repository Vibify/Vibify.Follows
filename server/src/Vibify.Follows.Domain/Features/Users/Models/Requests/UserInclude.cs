namespace Vibify.Follows.Domain.Features.Users.Models.Requests;

public record UserInclude(ICollection<FollowsIncludeDescriptor> Descriptors)
	: Include<FollowsDestinationType, FollowsIncludeType, FollowsIncludeDescriptor>(Descriptors);
