using Billify.Application.Common.Interfaces;
using Billify.Domain.Entities;
using MediatR;

namespace Billify.Application.Features.CustomerAccounts.Commands.CreateCustomerAccount;

public class CreateCustomerAccountCommandHandler : IRequestHandler<CreateCustomerAccountCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;
    private readonly IRealtimeNotifier _notifier;

    public CreateCustomerAccountCommandHandler(IApplicationDbContext context, ICurrentTenantService tenantService, IRealtimeNotifier notifier)
    {
        _context = context;
        _tenantService = tenantService;
        _notifier = notifier;
    }

    public async Task<long> Handle(CreateCustomerAccountCommand request, CancellationToken cancellationToken)
    {
        var customerAccount = CustomerAccount.Create(
            _tenantService.TenantId,
            request.Name,
            request.Email,
            request.CreditLimit);

        await _context.CustomerAccounts.AddAsync(customerAccount, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Broadcast real-time update
        await _notifier.BroadcastToTenantAsync(_tenantService.TenantId, "CustomerCreated", new
        {
            customerAccount.Id,
            customerAccount.Name,
            customerAccount.Email
        });
        await _notifier.BroadcastToTenantAsync(_tenantService.TenantId, "DashboardUpdated", new { Event = "CustomerCreated" });

        return customerAccount.Id;
    }
}
