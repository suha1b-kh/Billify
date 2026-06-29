namespace Billify.Application.Common.Interfaces;

public interface IRealtimeNotifier
{
    Task BroadcastToTenantAsync(long tenantId, string eventName, object data);
}
