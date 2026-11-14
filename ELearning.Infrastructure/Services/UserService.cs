using AutoMapper;
using ELearning.Application.DTOs;
using ELearning.Application.Interfaces;
using ELearning.Application.Services;
using ELearning.Domain.Entities;
using ELearning.Domain.Enums;
using ELearning.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Infrastructure.Services;

/// <summary>
/// Represents the service responsible for managing users
/// </summary>
public class UserService : GenericService<User, UserDto, int>, IUserService
{
    public UserService(IUnitOfWork uow, IMapper mapper)
        : base(uow, mapper)
    {
    }

    protected override IRepository<User, int> Repository => Uow.Users;

    public async Task ChangePasswordAsync(string email, string currentPassword, string newPassword, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(email))
            throw new ArgumentNullException(nameof(email), email);

        var user = await Repository.GetQueryable()
            .FirstOrDefaultAsync(u => u.Email == email, ct) ?? throw new KeyNotFoundException("User not found.");

        if (user.PasswordHash is null || !PasswordHelper.Verify(currentPassword, user.PasswordHash))
            throw new InvalidOperationException("Current password is incorrect.");

        if (newPassword.Length < 8)
            throw new InvalidOperationException("New password must be at least 8 characters.");

        user.PasswordHash = PasswordHelper.Hash(newPassword);
        await Repository.UpdateAsync(user, ct);
        await Uow.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken ct = default)
    {
        return await Mapper.ProjectTo<UserDto>(Query
            .OrderBy(u => u.Email))
            .ToListAsync(ct);
    }

    public async Task<UserDto?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await Mapper.ProjectTo<UserDto>(Query
            .Where(u => u.Email == email))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<UserDto> SignInWithGoogleAsync(GoogleUserDto googleUser, CancellationToken ct = default)
    {
        var existingUser = await Repository.GetQueryable()
           .FirstOrDefaultAsync(u => u.Email == googleUser.Email || u.GoogleId == googleUser.GoogleId, ct);

        if (existingUser == null)
        {
            var dto = new CreateUserDto
            {
                Email = googleUser.Email,
                FirstName = googleUser.FirstName,
                LastName = googleUser.LastName,
                ProfileImageUrl = googleUser.Picture,
                GoogleId = googleUser.GoogleId,
                Role = UserRole.Student
            };

            return await AddCoreAsync(dto, u => u.LastLoginAt = DateTime.UtcNow, ct);
        }

        existingUser.GoogleId ??= googleUser.GoogleId;
        existingUser.ProfileImageUrl = googleUser.Picture ?? existingUser.ProfileImageUrl;
        existingUser.LastLoginAt = DateTime.UtcNow;

        await Repository.UpdateAsync(existingUser, ct);
        await Uow.SaveChangesAsync(ct);

        return Mapper.Map<UserDto>(existingUser);
    }

    public async Task UpdateRoleAsync(int userId, UserRole role, CancellationToken ct = default)
    {
        var user = await Repository.GetByIdAsync(userId, ct)
            ?? throw new KeyNotFoundException("User not found.");

        // Ensure that at least one admin remains in the system
        if (user.Role == UserRole.Admin && role != UserRole.Admin)
        {
            var otherAdmins = await Repository.GetQueryable()
                .CountAsync(u => u.Role == UserRole.Admin && u.Id != userId, ct);

            if (otherAdmins == 0)
                throw new InvalidOperationException("At least one admin must remain.");
        }

        user.Role = role;
        await Repository.UpdateAsync(user, ct);
        await Uow.SaveChangesAsync(ct);
    }

    public async Task<UserDto?> ValidateAdminLoginAsync(string username, string password, CancellationToken ct = default)
    {
        var user = await Repository.GetQueryable()
            .FirstOrDefaultAsync(u => u.UserName == username, ct);

        if (user is null || user.Role != UserRole.Admin || user.PasswordHash is null)
            return null;

        if (!PasswordHelper.Verify(password, user.PasswordHash))
            return null;

        user.LastLoginAt = DateTime.UtcNow;
        await Uow.SaveChangesAsync(ct);

        return Mapper.Map<UserDto>(user);
    }

    protected override async Task OnAddingAsync(User user, CancellationToken ct)
    {
        if (await Repository.GetQueryable().AnyAsync(u => u.Email == user.Email, ct))
            throw new InvalidOperationException($"A user with email '{user.Email}' already exists.");
    }
}
