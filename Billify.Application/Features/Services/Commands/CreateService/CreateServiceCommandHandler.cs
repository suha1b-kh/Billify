using Billify.Application.Common.Interfaces;
using Billify.Domain.Entities;
using MediatR;

namespace Billify.Application.Features.Services.Commands.CreateService;

public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;

    public CreateServiceCommandHandler(IApplicationDbContext context, ICurrentTenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    public async Task<long> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<PricingType>(request.PricingType, true, out var pricingType))
            throw new InvalidOperationException($"Invalid pricing type: {request.PricingType}. Use 'Flat' or 'UsageBased'.");

        var service = Service.Create(
            _tenantService.TenantId,
            request.Name,
            pricingType,
            request.UnitPrice);

        await _context.Services.AddAsync(service, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return service.Id;
    }
}
