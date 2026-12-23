using Vibify.Follows.Presentation.Features.Follows.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Vibify.Follows.Presentation.Features.Follows.Helpers;

[Authorize]
public class FollowHub : Hub<IFollowHubClient>;
