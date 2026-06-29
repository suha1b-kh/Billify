using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Application.Features.CustomerAccounts.Queries.GetCustomerAccounts;
using Billify.Domain.Entities;
using Billify.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.CustomerAccounts.Queries.GetCustomerAccountById;

public record GetCustomerAccountByIdQuery(long Id) : IRequest<CustomerAccountDto>;

public class GetCustomerAccountByIdQueryHandler : IRequestHandler<GetCustomerAccountByIdQuery, CustomerAccountDto>
{
    private readonly IApplicationDbContext _context;
    public GetCustomerAccountByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<CustomerAccountDto> Handle(GetCustomerAccountByIdQuery request, CancellationToken ct)
    {
        var account = await _context.CustomerAccounts.FirstOrDefaultAsync(c => c.Id == request.Id, ct)
            ?? throw new NotFoundException(CustomerAccountErrors.NotFound(request.Id));

        // Balance = Sum(Debits) - Sum(Credits) from ledger
        var balance = await _context.LedgerEntries
            .Where(l => l.CustomerAccountId == request.Id)
            .SumAsync(l => l.EntryType == LedgerEntryType.Debit ? l.Amount : -l.Amount, ct);

        return new CustomerAccountDto
        {
            Id = account.Id,
            Name = account.Name,
            Email = account.Email,
            Status = account.Status.ToString(),
            CreditLimit = account.CreditLimit,
            Balance = balance
        };
    }
}
