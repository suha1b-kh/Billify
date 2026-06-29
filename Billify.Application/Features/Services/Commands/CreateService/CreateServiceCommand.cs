using MediatR;

namespace Billify.Application.Features.Services.Commands.CreateService;

public record CreateServiceCommand(
    string Name,
    string PricingType,
    decimal UnitPrice
) : IRequest<long>;
