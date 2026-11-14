using ELearning.Application.DTOs;
using ELearning.Domain.Enums;

namespace ELearning.Application.Services;

/// <summary>
/// Service interface for course-related operations
/// </summary>
public interface ICourseService
{
    Task<IReadOnlyList<CourseDto>> GetPublishedCoursesAsync(CancellationToken ct = default);
    Task<CourseDetailDto?> GetDetailAsync(int id, CancellationToken ct = default);
    Task<CourseDto> CreateAsync(CreateCourseDto dto, string instructorEmail, CancellationToken ct = default);
    Task<CourseDto> UpdateAsync(int id, UpdateCourseDto dto, CancellationToken ct = default);
    Task SetStatusAsync(int courseId, CourseStatus status, CancellationToken ct = default);
}
