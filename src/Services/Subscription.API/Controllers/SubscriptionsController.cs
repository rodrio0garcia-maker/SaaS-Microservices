using Microsoft.AspNetCore.Mvc;
using MediatR;
using Subscription.API.Application.Subscriptions.Commands;
using Subscription.API.Application.Subscriptions.Queries;

namespace Subscription.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SubscriptionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSubscriptionCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(id);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllSubscriptionsQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}