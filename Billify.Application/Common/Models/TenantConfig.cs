namespace Billify.Application.Common.Models;

public class TenantConfig
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string Currency { get; set; } = "USD";
    public string DefaultLanguage { get; set; } = "en";
}

public class TenantsSettings
{
    public List<TenantConfig> Tenants { get; set; } = [];
}
