using MediatR;

namespace Billify.Application.Features.CustomerAccounts.Queries.GetCustomerAccounts;

public record GetCustomerAccountsQuery : IRequest<List<CustomerAccountDto>>;
