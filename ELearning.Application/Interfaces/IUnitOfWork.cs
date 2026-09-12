using ELearning.Domain.Entities;

namespace ELearning.Application.Interfaces;

/// <summary>
/// Unit of Work pattern interface for managing multiple repositories
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    IRepository<User> Users { get; }
    IRepository<Course> Courses { get; }
    IRepository<Lesson> Lessons { get; }
    IRepository<Enrollment> Enrollments { get; }
    IRepository<LessonProgress> LessonProgresses { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
