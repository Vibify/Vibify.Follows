namespace Vibify.Follows.Domain.Features.Follows.Models.ValueObjects;

public record FollowId(UserId FollowerId, UserId FollowingId) : IEntityId;
