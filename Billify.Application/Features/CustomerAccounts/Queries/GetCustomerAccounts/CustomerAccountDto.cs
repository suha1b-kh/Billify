namespace Billify.Application.Features.CustomerAccounts.Queries.GetCustomerAccounts;

public class CustomerAccountDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public decimal Balance { get; set; }
}
