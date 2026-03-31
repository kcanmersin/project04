namespace Project04.Application.Features.Auth.DTOs;

public record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiry,
    UserInfoDto User
);

public record UserInfoDto(
    Guid Id,
    string Email,
    string? FullName,
    IList<string> Roles
);

public record TokenDto(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiry
);
