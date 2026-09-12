using ELearning.Domain.Entities;

namespace ELearning.Application.DTOs;

/// <summary>
/// Base DTO for User entity
/// </summary>
public class UserDto
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? ProfileImageUrl { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

/// <summary>
/// Create User DTO
/// </summary>
public class CreateUserDto
{
    public required string Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? GoogleId { get; set; }
    public UserRole Role { get; set; } = UserRole.Student;
}

/// <summary>
/// Update User DTO
/// </summary>
public class UpdateUserDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? ProfileImageUrl { get; set; }
}

/// <summary>
/// Google OAuth User DTO
/// </summary>
public class GoogleUserDto
{
    public required string GoogleId { get; set; }
    public required string Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Picture { get; set; }
}
