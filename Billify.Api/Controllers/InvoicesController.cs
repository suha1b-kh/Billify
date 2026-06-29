using Billify.Application.Common.Models;
using Billify.Application.Features.Invoices.Commands.CreateInvoice;
using Billify.Application.Features.Invoices.Queries.GetInvoiceById;
using Billify.Application.Features.Invoices.Queries.GetInvoices;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Billify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly ISender _sender;
    public InvoicesController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] long? customerAccountId, CancellationToken ct)
    {
        var result = await _sender.Send(new GetInvoicesQuery(customerAccountId), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetInvoiceByIdQuery(id), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceCommand command, CancellationToken ct)
    {
        var id = await _sender.Send(command, ct);
        return StatusCode(201, ApiResponse<object>.Created(new { id }));
    }
}
