namespace Billify.Application.Common.Interfaces;

public interface ICurrentTenantService
{
    long TenantId { get; }
}
