using AutoMapper;
using ELearning.Application.DTOs;
using ELearning.Application.Interfaces;
using ELearning.Application.Services;
using ELearning.Domain.Entities;

namespace ELearning.Infrastructure.Services;

/// <summary>
/// Represents the service responsible for managing lesson progress in the e-learning platform.
/// </summary>
public class LessonProgressService : GenericService<LessonProgress, LessonProgressDto, int>, ILessonProgressService
{
    public LessonProgressService(IUnitOfWork uow, IMapper mapper) : base(uow, mapper)
    {
    }

    protected override IRepository<LessonProgress, int> Repository => Uow.LessonProgresses;

    public Task<double> GetEnrollmentProgressAsync(int enrollmentId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<LessonProgressDto?> GetProgressAsync(int enrollmentId, int lessonId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsEnrollmentCompleteAsync(int enrollmentId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<LessonProgressDto> MarkCompleteAsync(int enrollmentId, int lessonId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
