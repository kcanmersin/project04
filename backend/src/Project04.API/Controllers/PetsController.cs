using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project04.Application.Features.Pets.Commands.CreatePet;
using Project04.Application.Features.Pets.Commands.DeleteMyPet;
using Project04.Application.Features.Pets.Commands.PetInteraction;
using Project04.Application.Features.Pets.Queries.GetMyPet;
using Project04.Application.Features.Pets.Queries.GetPetActions;
using Project04.Application.Features.Pets.Queries.GetPetCategories;

namespace Project04.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PetsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
        => Ok(await _mediator.Send(new GetPetCategoriesQuery()));

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreatePet(CreatePetCommand command)
        => Ok(await _mediator.Send(command));

    [Authorize]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMyPet()
        => Ok(await _mediator.Send(new GetMyPetQuery()));

    [Authorize]
    [HttpDelete("mine")]
    public async Task<IActionResult> DeleteMyPet()
        => Ok(await _mediator.Send(new DeleteMyPetCommand()));

    [Authorize]
    [HttpPost("feed")]
    public async Task<IActionResult> FeedPet()
        => Ok(await _mediator.Send(new FeedPetCommand()));

    [Authorize]
    [HttpPost("play")]
    public async Task<IActionResult> PlayWithPet()
        => Ok(await _mediator.Send(new PlayWithPetCommand()));

    [Authorize]
    [HttpPost("clean")]
    public async Task<IActionResult> CleanPet()
        => Ok(await _mediator.Send(new CleanPetCommand()));

    [Authorize]
    [HttpGet("actions")]
    public async Task<IActionResult> GetPetActions()
        => Ok(await _mediator.Send(new GetPetActionsQuery()));
}
