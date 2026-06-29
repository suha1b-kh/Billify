using MediatR;

namespace Billify.Application.Features.Subscriptions.Commands.CreateSubscription;

public record CreateSubscriptionCommand(
    long PlanId,
    long UserId,
    DateTime StartDate
) : IRequest<long>;
