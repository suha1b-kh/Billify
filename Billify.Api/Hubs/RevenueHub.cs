using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Billify.Api.Hubs;

[Authorize]
public class RevenueHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var tenantId = Context.User?.FindFirst("tenant_id")?.Value;
        if (!string.IsNullOrEmpty(tenantId))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"tenant-{tenantId}");

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var tenantId = Context.User?.FindFirst("tenant_id")?.Value;
        if (!string.IsNullOrEmpty(tenantId))
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"tenant-{tenantId}");

        await base.OnDisconnectedAsync(exception);
    }

    public static async Task BroadcastToTenant(IHubContext<RevenueHub> hub, string tenantId, string eventName, object data)
    {
        await hub.Clients.Group($"tenant-{tenantId}").SendAsync(eventName, data);
    }
}
