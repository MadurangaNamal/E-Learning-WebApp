using ELearning.Application.DTOs;

namespace ELearning.Application.Services;

/// <summary>
/// Service interface for managing lesson progress, 
/// including marking lessons as complete, retrieving progress for specific lessons and enrollments, and checking if an enrollment is complete.
/// </summary>
public interface ILessonProgressService
{
    Task<LessonProgressDto> MarkCompleteAsync(int enrollmentId, int lessonId, CancellationToken ct = default);
    Task<LessonProgressDto?> GetProgressAsync(int enrollmentId, int lessonId, CancellationToken ct = default);
    Task<double> GetEnrollmentProgressAsync(int enrollmentId, CancellationToken ct = default);
    Task<bool> IsEnrollmentCompleteAsync(int enrollmentId, CancellationToken ct = default);
}
