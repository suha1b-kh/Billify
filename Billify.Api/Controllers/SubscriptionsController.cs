using Billify.Application.Common.Models;
using Billify.Application.Features.Subscriptions.Commands.CreateSubscription;
using Billify.Application.Features.Subscriptions.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Billify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISender _sender;
    public SubscriptionsController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _sender.Send(new GetSubscriptionsQuery(), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetSubscriptionByIdQuery(id), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSubscriptionCommand command, CancellationToken ct)
    {
        var id = await _sender.Send(command, ct);
        return StatusCode(201, ApiResponse<object>.Created(new { id }));
    }
}
