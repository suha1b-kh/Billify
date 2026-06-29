using MediatR;

namespace Billify.Application.Features.CustomerAccounts.Commands.CreateCustomerAccount;

public record CreateCustomerAccountCommand(
    string Name,
    string Email,
    decimal CreditLimit
) : IRequest<long>;
