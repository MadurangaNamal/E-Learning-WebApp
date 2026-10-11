using ELearning.Application.DTOs;

namespace ELearning.Application.Services;

/// <summary>
/// Service interface for lesson-related operations, 
/// including retrieving lessons by course, adding lessons to a course, updating lessons, and deleting lessons.
/// </summary>
public interface ILessonService
{
    Task<IReadOnlyList<LessonDto>> GetByCourseAsync(int courseId, CancellationToken ct = default);
    Task<LessonDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<LessonDto> AddToCourseAsync(int courseId, CreateLessonDto dto, CancellationToken ct = default);
    Task<LessonDto> UpdateAsync(int id, UpdateLessonDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
