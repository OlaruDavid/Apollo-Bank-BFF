using Microsoft.AspNetCore.SignalR;

namespace Apollo.Application.Hubs;

public class NotificationHub : Hub
{
    public static readonly string HubUrl = "/hubs/notifications";
}
