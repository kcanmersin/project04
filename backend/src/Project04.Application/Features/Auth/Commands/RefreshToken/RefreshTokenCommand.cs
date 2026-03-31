using FluentValidation;
using MediatR;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Application.Features.Auth.DTOs;

namespace Project04.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string AccessToken, string RefreshToken) : IRequest<Result<TokenDto>>;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.AccessToken).NotEmpty();
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<TokenDto>>
{
    private readonly IJwtService _jwtService;
    private readonly IIdentityService _identityService;

    public RefreshTokenCommandHandler(IJwtService jwtService, IIdentityService identityService)
    {
        _jwtService = jwtService;
        _identityService = identityService;
    }

    public async Task<Result<TokenDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var userId = _jwtService.GetUserIdFromExpiredToken(request.AccessToken);
        if (userId == null)
            return Result<TokenDto>.Unauthorized("Gecersiz token.");

        var user = await _identityService.GetUserByIdAsync(userId.Value);
        if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return Result<TokenDto>.Unauthorized("Refresh token gecersiz veya suresi dolmus.");

        var roles = new List<string> { "User" };
        var newAccessToken = _jwtService.GenerateAccessToken(user, roles);
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        return Result<TokenDto>.Success(new TokenDto(newAccessToken, newRefreshToken, DateTime.UtcNow.AddHours(1)));
    }
}
