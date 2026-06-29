using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Plans.Queries;

public class GetPlansQueryHandler : IRequestHandler<GetPlansQuery, List<PlanDto>>
{
    private readonly IApplicationDbContext _context;
    public GetPlansQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<PlanDto>> Handle(GetPlansQuery request, CancellationToken ct)
    {
        return await _context.Plans
            .OrderBy(p => p.Name)
            .Select(p => new PlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                MonthlyPrice = p.MonthlyPrice,
                MaxUsers = p.MaxUsers,
                IsActive = true,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync(ct);
    }
}

public class GetPlanByIdQueryHandler : IRequestHandler<GetPlanByIdQuery, PlanDto>
{
    private readonly IApplicationDbContext _context;
    public GetPlanByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<PlanDto> Handle(GetPlanByIdQuery request, CancellationToken ct)
    {
        var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new NotFoundException(PlanErrors.NotFound(request.Id));

        return new PlanDto
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            MonthlyPrice = plan.MonthlyPrice,
            MaxUsers = plan.MaxUsers,
            IsActive = true,
            CreatedAt = plan.CreatedAt
        };
    }
}
