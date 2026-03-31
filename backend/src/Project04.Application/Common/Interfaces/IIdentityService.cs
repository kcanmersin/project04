using Project04.Domain.Entities;

namespace Project04.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<Result<Guid>> CreateUserAsync(string email, string fullName, string password);
    Task<Result<User>> ValidateUserAsync(string email, string password);
    Task<Result<bool>> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);
    Task<Result<string>> GeneratePasswordResetTokenAsync(string email);
    Task<Result<bool>> ResetPasswordAsync(string email, string token, string newPassword);
    Task<Result<bool>> AssignRoleAsync(Guid userId, string role);
    Task<bool> IsInRoleAsync(Guid userId, string role);
    Task<User?> GetUserByIdAsync(Guid userId);
    Task<User?> GetUserByEmailAsync(string email);
    Task<int> GetUserCountAsync();
    Task<Result<bool>> UpdateUserAsync(User user);
}
