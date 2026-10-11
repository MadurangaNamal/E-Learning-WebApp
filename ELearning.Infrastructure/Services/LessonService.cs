using AutoMapper;
using ELearning.Application.DTOs;
using ELearning.Application.Interfaces;
using ELearning.Application.Services;
using ELearning.Domain.Entities;

namespace ELearning.Infrastructure.Services;

/// <summary>
/// Represents the service responsible for managing lessons in the e-learning platform.
/// </summary>
public class LessonService : GenericService<Lesson, LessonDto, int>, ILessonService
{
    public LessonService(IUnitOfWork uow, IMapper mapper)
        : base(uow, mapper)
    {
    }

    protected override IRepository<Lesson, int> Repository => Uow.Lessons;

    public Task<LessonDto> AddToCourseAsync(int courseId, CreateLessonDto dto, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<LessonDto>> GetByCourseAsync(int courseId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<LessonDto> UpdateAsync(int id, UpdateLessonDto dto, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
