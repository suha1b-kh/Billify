using MediatR;

namespace Billify.Application.Features.Plans.Commands.CreatePlan;

public record CreatePlanCommand(
    string Name,
    string Description,
    decimal MonthlyPrice,
    int MaxUsers
) : IRequest<long>;
