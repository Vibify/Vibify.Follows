using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using Vibify.Follows.Presentation.Features.Follows.Abstractions;

namespace Vibify.Follows.Presentation.Features.Follows.Helpers;

[Authorize]
public class FollowHub : Hub<IFollowHubClient>;
