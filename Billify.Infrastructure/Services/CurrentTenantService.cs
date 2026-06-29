using Billify.Application.Common.Interfaces;
using Billify.Application.Common.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Billify.Infrastructure.Services;

public class CurrentTenantService : ICurrentTenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly List<TenantConfig> _tenants;

    public CurrentTenantService(IHttpContextAccessor httpContextAccessor, IOptions<TenantsSettings> tenantsSettings)
    {
        _httpContextAccessor = httpContextAccessor;
        _tenants = tenantsSettings.Value.Tenants;
    }

    public long TenantId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User?.FindFirst("tenant_id")?.Value;
            if (long.TryParse(claim, out var tenantId))
                return tenantId;

            // Default to first active tenant for development
            return _tenants.FirstOrDefault(t => t.IsActive)?.Id ?? 0;
        }
    }

    public TenantConfig? GetCurrentTenant()
    {
        return _tenants.FirstOrDefault(t => t.Id == TenantId);
    }

    public TenantConfig? GetTenant(long tenantId)
    {
        return _tenants.FirstOrDefault(t => t.Id == tenantId);
    }
}
