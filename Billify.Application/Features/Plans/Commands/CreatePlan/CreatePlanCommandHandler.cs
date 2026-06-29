using Billify.Application.Common.Interfaces;
using Billify.Domain.Entities;
using MediatR;

namespace Billify.Application.Features.Plans.Commands.CreatePlan;

public class CreatePlanCommandHandler : IRequestHandler<CreatePlanCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;

    public CreatePlanCommandHandler(IApplicationDbContext context, ICurrentTenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    public async Task<long> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
    {
        var plan = Plan.Create(
            _tenantService.TenantId,
            request.Name,
            request.Description,
            request.MonthlyPrice,
            request.MaxUsers);

        await _context.Plans.AddAsync(plan, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return plan.Id;
    }
}
