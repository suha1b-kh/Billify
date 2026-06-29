using MediatR;

namespace Billify.Application.Features.Plans.Queries;

public record GetPlansQuery : IRequest<List<PlanDto>>;

public record GetPlanByIdQuery(long Id) : IRequest<PlanDto>;
