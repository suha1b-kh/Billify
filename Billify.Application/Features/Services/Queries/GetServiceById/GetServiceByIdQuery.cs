using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Application.Features.Services.Queries.GetServices;
using Billify.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Services.Queries.GetServiceById;

public record GetServiceByIdQuery(long Id) : IRequest<ServiceDto>;

public class GetServiceByIdQueryHandler : IRequestHandler<GetServiceByIdQuery, ServiceDto>
{
    private readonly IApplicationDbContext _context;
    public GetServiceByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ServiceDto> Handle(GetServiceByIdQuery request, CancellationToken ct)
    {
        var svc = await _context.Services.FirstOrDefaultAsync(s => s.Id == request.Id, ct)
            ?? throw new NotFoundException(ServiceErrors.NotFound(request.Id));

        return new ServiceDto
        {
            Id = svc.Id,
            Name = svc.Name,
            PricingType = svc.PricingType.ToString(),
            UnitPrice = svc.UnitPrice,
            IsActive = svc.IsActive
        };
    }
}
