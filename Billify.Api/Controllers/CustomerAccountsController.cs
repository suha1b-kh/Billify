using Billify.Application.Common.Models;
using Billify.Application.Features.CustomerAccounts.Commands.CreateCustomerAccount;
using Billify.Application.Features.CustomerAccounts.Queries.GetCustomerAccountById;
using Billify.Application.Features.CustomerAccounts.Queries.GetCustomerAccounts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Billify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerAccountsController : ControllerBase
{
    private readonly ISender _sender;
    public CustomerAccountsController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _sender.Send(new GetCustomerAccountsQuery(), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetCustomerAccountByIdQuery(id), ct);
        return Ok(ApiResponse<object>.Success(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerAccountCommand command, CancellationToken ct)
    {
        var id = await _sender.Send(command, ct);
        return StatusCode(201, ApiResponse<object>.Created(new { id }));
    }
}
