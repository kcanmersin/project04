using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project04.Application.Features.Couples.Commands.CreateCouple;
using Project04.Application.Features.Couples.Commands.DissolveCouple;
using Project04.Application.Features.Couples.Commands.JoinCouple;
using Project04.Application.Features.Couples.Queries.GetMyCouple;

namespace Project04.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CouplesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CouplesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> CreateCouple()
        => Ok(await _mediator.Send(new CreateCoupleCommand()));

    [HttpPost("join")]
    public async Task<IActionResult> JoinCouple(JoinCoupleCommand command)
        => Ok(await _mediator.Send(command));

    [HttpGet("mine")]
    public async Task<IActionResult> GetMyCouple()
        => Ok(await _mediator.Send(new GetMyCoupleQuery()));

    [HttpDelete("mine")]
    public async Task<IActionResult> DissolveCouple()
        => Ok(await _mediator.Send(new DissolveCoupleCommand()));
}
