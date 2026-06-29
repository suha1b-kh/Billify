using MediatR;

namespace Billify.Application.Features.Services.Queries.GetServices;

public record GetServicesQuery : IRequest<List<ServiceDto>>;
