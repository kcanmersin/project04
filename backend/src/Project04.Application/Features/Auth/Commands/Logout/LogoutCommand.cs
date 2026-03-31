using MediatR;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;

namespace Project04.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(Guid UserId) : IRequest<Result<bool>>;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result<bool>>
{
    private readonly IIdentityService _identityService;

    public LogoutCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<bool>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.GetUserByIdAsync(request.UserId);
        if (user == null)
            return Result<bool>.NotFound("Kullanici bulunamadi.");

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;

        return Result<bool>.Success(true);
    }
}
