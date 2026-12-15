using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SoruCevapPortal.Hubs;

[Authorize(Roles = "Admin")]
public class AdminNotificationHub : Hub
{
}
