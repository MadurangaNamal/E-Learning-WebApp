using AutoMapper;
using ELearning.Application.Interfaces;
using ELearning.Application.Services;
using ELearning.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ELearning.Infrastructure.Services;

/// <summary>
/// Generic service implementation for CRUD operations on entities
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <typeparam name="TDto"></typeparam>
/// <typeparam name="TKey"></typeparam>
public abstract class GenericService<TEntity, TDto, TKey> : IGenericService<TEntity, TDto, TKey>
    where TEntity : class, IEntity<TKey>
    where TDto : class
    where TKey : struct
{
    protected readonly IUnitOfWork Uow;
    protected readonly IMapper Mapper;

    protected GenericService(IUnitOfWork uow, IMapper mapper)
    {
        Uow = uow;
        Mapper = mapper;
    }

    // Access the repository for the specific entity type
    protected abstract IRepository<TEntity, TKey> Repository { get; }

    // Provide a queryable interface for the entity type, allowing for LINQ queries
    protected IQueryable<TEntity> Query => Repository.GetQueryable().AsNoTracking();

    public virtual async Task<TDto?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return await Mapper.ProjectTo<TDto>(Query.Where(ById(id)))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<TDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Mapper.ProjectTo<TDto>(Query).ToListAsync(cancellationToken);
    }

    public virtual Task<TDto> AddAsync(dynamic createDto, CancellationToken cancellationToken = default)
    {
        object source = createDto;
        return AddCoreAsync(source, null, cancellationToken);
    }

    public virtual async Task<TDto> UpdateAsync(TKey id, dynamic updateDto, CancellationToken cancellationToken = default)
    {
        object source = updateDto;
        ArgumentNullException.ThrowIfNull(source);

        var entity = await Repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"{typeof(TEntity).Name} with id {id} was not found.");

        Mapper.Map(source, entity, source.GetType(), typeof(TEntity));

        await Repository.UpdateAsync(entity, cancellationToken);
        await Uow.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken) ?? Mapper.Map<TDto>(entity);
    }

    public virtual async Task DeleteAsync(TKey id, CancellationToken cancellationToken = default)
    {
        if (!await Repository.ExistsAsync(id, cancellationToken))
            throw new KeyNotFoundException($"{typeof(TEntity).Name} with id {id} was not found.");

        await Repository.DeleteAsync(id, cancellationToken); // soft delete
        await Uow.SaveChangesAsync(cancellationToken);
    }

    // ---------- helpers for derived services ----------
    protected async Task<TDto> AddCoreAsync(object createDto, Action<TEntity>? configure, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(createDto);

        var entity = Mapper.Map<TEntity>(createDto);
        configure?.Invoke(entity);

        await OnAddingAsync(entity, ct);
        await Repository.AddAsync(entity, ct);
        await Uow.SaveChangesAsync(ct);

        return await GetByIdAsync(entity.Id, ct) ?? Mapper.Map<TDto>(entity);
    }

    protected virtual Task OnAddingAsync(TEntity entity, CancellationToken ct) => Task.CompletedTask;

    // Builds e => e.Id == id as a real equality so EF can translate it for any TKey.
    private static Expression<Func<TEntity, bool>> ById(TKey id)
    {
        // Create a parameter expression representing an entity of type TEntity
        var e = Expression.Parameter(typeof(TEntity), "e");

        var body = Expression.Equal(
            Expression.Property(e, nameof(IEntity<TKey>.Id)),
            Expression.Constant(id, typeof(TKey)));

        return Expression.Lambda<Func<TEntity, bool>>(body, e);
    }
}
