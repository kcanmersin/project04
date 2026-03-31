using MediatR;
using Microsoft.AspNetCore.Mvc;
using Project04.Application.Features.Auth.Commands.ForgotPassword;
using Project04.Application.Features.Auth.Commands.Login;
using Project04.Application.Features.Auth.Commands.Logout;
using Project04.Application.Features.Auth.Commands.RefreshToken;
using Project04.Application.Features.Auth.Commands.Register;
using Project04.Application.Features.Auth.Commands.ResetPassword;
using Project04.Application.Common.Interfaces;

namespace Project04.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public AuthController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterCommand command) => Ok(await _mediator.Send(command));

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginCommand command) => Ok(await _mediator.Send(command));

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(RefreshTokenCommand command) => Ok(await _mediator.Send(command));

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordCommand command) => Ok(await _mediator.Send(command));

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordCommand command) => Ok(await _mediator.Send(command));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (_currentUser.UserId == null) return Unauthorized();
        return Ok(await _mediator.Send(new LogoutCommand(_currentUser.UserId.Value)));
    }
}
