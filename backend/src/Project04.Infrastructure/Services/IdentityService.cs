using Microsoft.AspNetCore.Identity;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Domain.Entities;

namespace Project04.Infrastructure.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;

    public IdentityService(UserManager<User> userManager, RoleManager<Role> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<Result<Guid>> CreateUserAsync(string email, string fullName, string password)
    {
        var user = new User
        {
            UserName = email,
            Email = email,
            FullName = fullName
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            return Result<Guid>.Failure(errors);
        }

        return Result<Guid>.Success(user.Id);
    }

    public async Task<Result<User>> ValidateUserAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Result<User>.Failure("Email veya sifre hatali.", 401);

        var isValid = await _userManager.CheckPasswordAsync(user, password);
        if (!isValid)
            return Result<User>.Failure("Email veya sifre hatali.", 401);

        return Result<User>.Success(user);
    }

    public async Task<Result<bool>> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return Result<bool>.NotFound("Kullanici bulunamadi.");

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
            return Result<bool>.Failure(string.Join("; ", result.Errors.Select(e => e.Description)));

        return Result<bool>.Success(true);
    }

    public async Task<Result<string>> GeneratePasswordResetTokenAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return Result<string>.NotFound("Kullanici bulunamadi.");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return Result<string>.Success(token);
    }

    public async Task<Result<bool>> ResetPasswordAsync(string email, string token, string newPassword)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return Result<bool>.NotFound("Kullanici bulunamadi.");

        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
        if (!result.Succeeded)
            return Result<bool>.Failure(string.Join("; ", result.Errors.Select(e => e.Description)));

        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> AssignRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return Result<bool>.NotFound("Kullanici bulunamadi.");

        if (!await _roleManager.RoleExistsAsync(role))
            await _roleManager.CreateAsync(new Role { Name = role });

        var result = await _userManager.AddToRoleAsync(user, role);
        if (!result.Succeeded)
            return Result<bool>.Failure(string.Join("; ", result.Errors.Select(e => e.Description)));

        return Result<bool>.Success(true);
    }

    public async Task<bool> IsInRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user != null && await _userManager.IsInRoleAsync(user, role);
    }

    public async Task<User?> GetUserByIdAsync(Guid userId)
        => await _userManager.FindByIdAsync(userId.ToString());

    public async Task<User?> GetUserByEmailAsync(string email)
        => await _userManager.FindByEmailAsync(email);

    public async Task<int> GetUserCountAsync()
        => await Task.FromResult(_userManager.Users.Count());

    public async Task<Result<bool>> UpdateUserAsync(User user)
    {
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return Result<bool>.Failure(string.Join("; ", result.Errors.Select(e => e.Description)));

        return Result<bool>.Success(true);
    }
}
