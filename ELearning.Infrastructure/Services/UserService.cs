using AutoMapper;
using ELearning.Application.DTOs;
using ELearning.Application.Interfaces;
using ELearning.Application.Services;
using ELearning.Domain.Entities;

namespace ELearning.Infrastructure.Services;

/// <summary>
/// Represents the service responsible for managing users in the e-learning platform.
/// </summary>
public class UserService : GenericService<User, UserDto, int>, IUserService
{
    public UserService(IUnitOfWork uow, IMapper mapper) : base(uow, mapper)
    {
    }

    protected override IRepository<User, int> Repository => Uow.Users;

    public Task<UserDto?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<UserDto> SignInWithGoogleAsync(GoogleUserDto googleUser, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
