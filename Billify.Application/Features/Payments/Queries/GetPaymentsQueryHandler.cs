using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Payments.Queries;

public class GetPaymentsQueryHandler : IRequestHandler<GetPaymentsQuery, List<PaymentDto>>
{
    private readonly IApplicationDbContext _context;
    public GetPaymentsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<PaymentDto>> Handle(GetPaymentsQuery request, CancellationToken ct)
    {
        return await _context.Payments
            .Join(_context.CustomerAccounts, p => p.CustomerAccountId, c => c.Id, (p, c) => new PaymentDto
            {
                Id = p.Id,
                InvoiceId = p.InvoiceId,
                CustomerAccountId = p.CustomerAccountId,
                CustomerName = c.Name,
                Amount = p.Amount,
                Method = p.Method,
                Status = p.Status.ToString(),
                IdempotencyKey = p.IdempotencyKey,
                CreatedAt = p.CreatedAt
            })
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);
    }
}

public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, PaymentDto>
{
    private readonly IApplicationDbContext _context;
    public GetPaymentByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<PaymentDto> Handle(GetPaymentByIdQuery request, CancellationToken ct)
    {
        var dto = await _context.Payments
            .Where(p => p.Id == request.Id)
            .Join(_context.CustomerAccounts, p => p.CustomerAccountId, c => c.Id, (p, c) => new PaymentDto
            {
                Id = p.Id,
                InvoiceId = p.InvoiceId,
                CustomerAccountId = p.CustomerAccountId,
                CustomerName = c.Name,
                Amount = p.Amount,
                Method = p.Method,
                Status = p.Status.ToString(),
                IdempotencyKey = p.IdempotencyKey,
                CreatedAt = p.CreatedAt
            })
            .FirstOrDefaultAsync(ct);

        return dto ?? throw new NotFoundException(PaymentErrors.InvoiceNotFound(request.Id));
    }
}
