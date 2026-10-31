using AutoMapper;
using ELearning.Application.DTOs;
using ELearning.Application.Interfaces;
using ELearning.Application.Services;
using ELearning.Domain.Entities;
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

    public async Task<UserDto?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await Mapper.ProjectTo<UserDto>(Query
            .Where(u => u.Email == email))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<UserDto> SignInWithGoogleAsync(GoogleUserDto googleUser, CancellationToken ct = default)
    {
        var existing = await Repository.GetQueryable()
           .FirstOrDefaultAsync(u => u.Email == googleUser.Email || u.GoogleId == googleUser.GoogleId, ct);

        if (existing == null)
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

        existing.GoogleId ??= googleUser.GoogleId;
        existing.ProfileImageUrl = googleUser.Picture ?? existing.ProfileImageUrl;
        existing.LastLoginAt = DateTime.UtcNow;

        await Repository.UpdateAsync(existing, ct);
        await Uow.SaveChangesAsync(ct);

        return Mapper.Map<UserDto>(existing);
    }

    protected override async Task OnAddingAsync(User user, CancellationToken ct)
    {
        if (await Repository.GetQueryable().AnyAsync(u => u.Email == user.Email, ct))
            throw new InvalidOperationException($"A user with email '{user.Email}' already exists.");
    }
}
