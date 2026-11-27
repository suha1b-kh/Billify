using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Billify.Api.Hubs;

[Authorize]
public class RevenueHub : Hub
{
    /// <summary>
    /// Single client-side method name every broadcast is delivered under.
    /// The browser registers one listener for this and reads the real event
    /// name from the first argument. Keep in sync with the client hook.
    /// </summary>
    public const string ClientMethod = "ReceiveEvent";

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

    // No client-callable methods by design. Group membership is derived from the
    // signed tenant_id claim in OnConnectedAsync, never from client input — a
    // client-supplied group name would allow cross-tenant subscription.

    public static async Task BroadcastToTenant(IHubContext<RevenueHub> hub, string tenantId, string eventName, object data)
    {
        await hub.Clients.Group($"tenant-{tenantId}").SendAsync(ClientMethod, eventName, data);
    }
}
