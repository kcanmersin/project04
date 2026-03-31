using FluentValidation;
using MediatR;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Application.Features.Auth.DTOs;

namespace Project04.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<Result<AuthResponseDto>>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(IIdentityService identityService, IJwtService jwtService)
    {
        _identityService = identityService;
        _jwtService = jwtService;
    }

    public async Task<Result<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var validateResult = await _identityService.ValidateUserAsync(request.Email, request.Password);
        if (!validateResult.IsSuccess)
            return Result<AuthResponseDto>.Failure(validateResult.Error!, 401);

        var user = validateResult.Data!;
        if (user.IsBanned)
            return Result<AuthResponseDto>.Forbidden("Hesabiniz askiya alinmistir.");

        var roles = new List<string> { "User" };
        var accessToken = _jwtService.GenerateAccessToken(user, roles);
        var refreshToken = _jwtService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        var response = new AuthResponseDto(
            accessToken, refreshToken, DateTime.UtcNow.AddHours(1),
            new UserInfoDto(user.Id, user.Email!, user.FullName, roles));

        return Result<AuthResponseDto>.Success(response);
    }
}
