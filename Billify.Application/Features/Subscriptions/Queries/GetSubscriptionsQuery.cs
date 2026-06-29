using MediatR;

namespace Billify.Application.Features.Subscriptions.Queries;

public record GetSubscriptionsQuery : IRequest<List<SubscriptionDto>>;

public record GetSubscriptionByIdQuery(long Id) : IRequest<SubscriptionDto>;
