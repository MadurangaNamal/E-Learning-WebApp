using ELearning.Application.Interfaces;
using ELearning.Domain.Entities;
using ELearning.Infrastructure.Data;
using ELearning.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace ELearning.Infrastructure.UnitOfWork;

/// <summary>
/// Unit of Work pattern implementation for managing multiple repositories
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ELearningDbContext _context;
    private IDbContextTransaction? _transaction;

    // private repositories for each entity type, initialized lazily
    private IRepository<User>? _users;
    private IRepository<Course>? _courses;
    private IRepository<Lesson>? _lessons;
    private IRepository<Enrollment>? _enrollments;
    private IRepository<LessonProgress>? _lessonProgresses;

    public UnitOfWork(ELearningDbContext context)
    {
        _context = context;
    }

    // Lazy loading of repositories to ensure they are only created when needed
    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<Course> Courses => _courses ??= new Repository<Course>(_context);
    public IRepository<Lesson> Lessons => _lessons ??= new Repository<Lesson>(_context);
    public IRepository<Enrollment> Enrollments => _enrollments ??= new Repository<Enrollment>(_context);
    public IRepository<LessonProgress> LessonProgresses => _lessonProgresses ??= new Repository<LessonProgress>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await SaveChangesAsync(cancellationToken);
            await _transaction?.CommitAsync(cancellationToken)!;
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _transaction?.RollbackAsync(cancellationToken)!;
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
            await _transaction.DisposeAsync();

        await _context.DisposeAsync();
    }
}
