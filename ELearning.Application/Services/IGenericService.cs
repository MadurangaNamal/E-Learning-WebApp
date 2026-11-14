using ELearning.Domain.Common;

namespace ELearning.Application.Services;

/// <summary>
/// Generic service interface for business logic operations on entities
/// </summary>
/// <typeparam name="TEntity">Entity type</typeparam>
/// <typeparam name="TDto">DTO type</typeparam>
/// <typeparam name="TKey">Primary key type</typeparam>
public interface IGenericService<TEntity, TDto, TKey>
    where TEntity : class, IEntity<TKey>
    where TDto : class
    where TKey : struct
{
    Task<TDto?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TDto> AddAsync(dynamic createDto, CancellationToken cancellationToken = default);
    Task<TDto> UpdateAsync(TKey id, dynamic updateDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(TKey id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Generic service interface with int key
/// </summary>
/// <typeparam name="TEntity">Entity type</typeparam>
/// <typeparam name="TDto">DTO type</typeparam>
public interface IGenericService<TEntity, TDto> : IGenericService<TEntity, TDto, int>
    where TEntity : class, IEntity
    where TDto : class
{
}
