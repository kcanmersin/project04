using Project04.Domain.Entities;

namespace Project04.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user, IList<string> roles);
    string GenerateRefreshToken();
    Guid? GetUserIdFromExpiredToken(string token);
}
