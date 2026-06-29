using Billify.Application.Common.Models;
using Billify.Application.Features.Plans.Commands.CreatePlan;
using Billify.Application.Features.Plans.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Billify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly ISender _sender;
    public PlansController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _sender.Send(new GetPlansQuery(), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetPlanByIdQuery(id), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePlanCommand command, CancellationToken ct)
    {
        var id = await _sender.Send(command, ct);
        return StatusCode(201, ApiResponse<object>.Created(new { id }));
    }
}
