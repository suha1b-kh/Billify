using Billify.Application.Common.Models;
using Billify.Application.Features.Services.Commands.CreateService;
using Billify.Application.Features.Services.Queries.GetServiceById;
using Billify.Application.Features.Services.Queries.GetServices;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Billify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly ISender _sender;
    public ServicesController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _sender.Send(new GetServicesQuery(), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetServiceByIdQuery(id), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServiceCommand command, CancellationToken ct)
    {
        var id = await _sender.Send(command, ct);
        return StatusCode(201, ApiResponse<object>.Created(new { id }));
    }
}
