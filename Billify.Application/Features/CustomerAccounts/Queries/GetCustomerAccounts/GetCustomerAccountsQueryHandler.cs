using Billify.Application.Common.Interfaces;
using Billify.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.CustomerAccounts.Queries.GetCustomerAccounts;

public class GetCustomerAccountsQueryHandler : IRequestHandler<GetCustomerAccountsQuery, List<CustomerAccountDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCustomerAccountsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CustomerAccountDto>> Handle(GetCustomerAccountsQuery request, CancellationToken cancellationToken)
    {
        var accounts = await _context.CustomerAccounts
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        var accountIds = accounts.Select(a => a.Id).ToList();

        // Balance = Sum(Debits) - Sum(Credits) from ledger
        var balances = await _context.LedgerEntries
            .Where(l => accountIds.Contains(l.CustomerAccountId))
            .GroupBy(l => l.CustomerAccountId)
            .Select(g => new
            {
                CustomerAccountId = g.Key,
                Balance = g.Sum(l => l.EntryType == LedgerEntryType.Debit ? l.Amount : -l.Amount)
            })
            .ToDictionaryAsync(x => x.CustomerAccountId, x => x.Balance, cancellationToken);

        return accounts.Select(a => new CustomerAccountDto
        {
            Id = a.Id,
            Name = a.Name,
            Email = a.Email,
            Status = a.Status.ToString(),
            CreditLimit = a.CreditLimit,
            Balance = balances.GetValueOrDefault(a.Id, 0)
        }).ToList();
    }
}
