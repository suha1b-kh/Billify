using Billify.Application.Common.Interfaces;
using Billify.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Billify.Api.Services;

public class SignalRRealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<RevenueHub> _hub;

    public SignalRRealtimeNotifier(IHubContext<RevenueHub> hub) => _hub = hub;

    public async Task BroadcastToTenantAsync(long tenantId, string eventName, object data)
    {
        await RevenueHub.BroadcastToTenant(_hub, tenantId.ToString(), eventName, data);
    }
}
