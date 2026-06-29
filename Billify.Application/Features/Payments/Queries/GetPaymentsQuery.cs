using MediatR;

namespace Billify.Application.Features.Payments.Queries;

public record GetPaymentsQuery : IRequest<List<PaymentDto>>;

public record GetPaymentByIdQuery(long Id) : IRequest<PaymentDto>;
