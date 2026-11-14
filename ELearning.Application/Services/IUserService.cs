using ELearning.Application.DTOs;
using ELearning.Domain.Enums;

namespace ELearning.Application.Services;

/// <summary>
/// Service interface for user-related operations, 
/// including retrieving user information and signing in with Google.
/// </summary>
public interface IUserService
{
    Task<UserDto?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<UserDto> SignInWithGoogleAsync(GoogleUserDto googleUser, CancellationToken ct = default);
    Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken ct = default);
    Task<UserDto?> ValidateAdminLoginAsync(string username, string password, CancellationToken ct = default);
    Task UpdateRoleAsync(int userId, UserRole role, CancellationToken ct = default);
    Task ChangePasswordAsync(string email, string currentPassword, string newPassword, CancellationToken ct = default);
}
