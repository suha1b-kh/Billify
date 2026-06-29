using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Subscriptions.Queries;

public class GetSubscriptionsQueryHandler : IRequestHandler<GetSubscriptionsQuery, List<SubscriptionDto>>
{
    private readonly IApplicationDbContext _context;
    public GetSubscriptionsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<SubscriptionDto>> Handle(GetSubscriptionsQuery request, CancellationToken ct)
    {
        return await _context.Subscriptions
            .Join(_context.Plans, s => s.PlanId, p => p.Id, (s, p) => new { s, PlanName = p.Name })
            .Join(_context.Users, x => x.s.UserId, u => u.Id, (x, u) => new SubscriptionDto
            {
                Id = x.s.Id,
                PlanId = x.s.PlanId,
                PlanName = x.PlanName,
                UserId = x.s.UserId,
                UserEmail = u.Email,
                StartDate = x.s.StartDate,
                EndDate = x.s.EndDate,
                Status = x.s.Status.ToString(),
                CreatedAt = x.s.CreatedAt
            })
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(ct);
    }
}

public class GetSubscriptionByIdQueryHandler : IRequestHandler<GetSubscriptionByIdQuery, SubscriptionDto>
{
    private readonly IApplicationDbContext _context;
    public GetSubscriptionByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<SubscriptionDto> Handle(GetSubscriptionByIdQuery request, CancellationToken ct)
    {
        var dto = await _context.Subscriptions
            .Where(s => s.Id == request.Id)
            .Join(_context.Plans, s => s.PlanId, p => p.Id, (s, p) => new { s, PlanName = p.Name })
            .Join(_context.Users, x => x.s.UserId, u => u.Id, (x, u) => new SubscriptionDto
            {
                Id = x.s.Id,
                PlanId = x.s.PlanId,
                PlanName = x.PlanName,
                UserId = x.s.UserId,
                UserEmail = u.Email,
                StartDate = x.s.StartDate,
                EndDate = x.s.EndDate,
                Status = x.s.Status.ToString(),
                CreatedAt = x.s.CreatedAt
            })
            .FirstOrDefaultAsync(ct);

        return dto ?? throw new NotFoundException(SubscriptionErrors.NotFound(request.Id));
    }
}
