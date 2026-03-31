namespace Project04.Application.Features.Couples.DTOs;

public record CoupleDto(
    Guid Id,
    string InviteCode,
    string Status,
    CoupleUserDto Creator,
    CoupleUserDto? Partner,
    DateTime CreatedAt
);

public record CoupleUserDto(
    Guid Id,
    string FullName,
    string Email
);
