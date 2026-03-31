using FluentValidation;
using MediatR;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Application.Features.Auth.DTOs;
using Project04.Domain.Enums;

namespace Project04.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Email, string FullName, string Password, string ConfirmPassword)
    : IRequest<Result<AuthResponseDto>>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.ConfirmPassword).Equal(x => x.Password).WithMessage("Sifreler eslesimiyor.");
    }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;

    public RegisterCommandHandler(IIdentityService identityService, IJwtService jwtService)
    {
        _identityService = identityService;
        _jwtService = jwtService;
    }

    public async Task<Result<AuthResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var createResult = await _identityService.CreateUserAsync(request.Email, request.FullName, request.Password);
        if (!createResult.IsSuccess)
            return Result<AuthResponseDto>.Failure(createResult.Error!);

        var user = await _identityService.GetUserByIdAsync(createResult.Data);
        if (user == null)
            return Result<AuthResponseDto>.Failure("Kullanici olusturulamadi.");

        var userCount = await _identityService.GetUserCountAsync();
        var roleToAssign = userCount == 1 ? RoleType.SuperAdmin.ToString() : RoleType.User.ToString();
        await _identityService.AssignRoleAsync(user.Id, roleToAssign);

        var roles = new List<string> { roleToAssign };
        var accessToken = _jwtService.GenerateAccessToken(user, roles);
        var refreshToken = _jwtService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        var response = new AuthResponseDto(
            accessToken, refreshToken, DateTime.UtcNow.AddHours(1),
            new UserInfoDto(user.Id, user.Email!, user.FullName, roles));

        return Result<AuthResponseDto>.Created(response);
    }
}
