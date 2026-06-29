using MediatR;

namespace Billify.Application.Features.Payments.Commands.RefundPayment;

public record RefundPaymentCommand(long PaymentId, decimal? Amount = null) : IRequest<long>;
