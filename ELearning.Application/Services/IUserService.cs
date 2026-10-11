using ELearning.Application.DTOs;

namespace ELearning.Application.Services;

/// <summary>
/// Service interface for user-related operations, 
/// including retrieving user information and signing in with Google.
/// </summary>
public interface IUserService
{
    Task<UserDto?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<UserDto> SignInWithGoogleAsync(GoogleUserDto googleUser, CancellationToken ct = default);
}
