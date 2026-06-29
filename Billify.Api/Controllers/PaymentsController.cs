using Billify.Application.Common.Models;
using Billify.Application.Features.Payments.Commands.PayInvoice;
using Billify.Application.Features.Payments.Commands.RefundPayment;
using Billify.Application.Features.Payments.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Billify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly ISender _sender;
    public PaymentsController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _sender.Send(new GetPaymentsQuery(), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetPaymentByIdQuery(id), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpPost]
    public async Task<IActionResult> Pay([FromBody] PayInvoiceCommand command, CancellationToken ct)
    {
        var id = await _sender.Send(command, ct);
        return Ok(ApiResponse<object>.Success(new { id }, "Payment processed successfully"));
    }

    [HttpPost("{id:long}/refund")]
    public async Task<IActionResult> Refund(long id, [FromBody] RefundRequest? request, CancellationToken ct)
    {
        var result = await _sender.Send(new RefundPaymentCommand(id, request?.Amount), ct);
        return Ok(ApiResponse<object>.Success(new { id = result }, "Refund processed successfully"));
    }
}

public record RefundRequest(decimal? Amount);
