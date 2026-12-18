using ELearning.Application.DTOs;

namespace ELearning.Application.Services;

/// <summary>
/// Service interface for enrollment-related operations
/// </summary>
public interface IEnrollmentService
{
    Task<EnrollmentDto> EnrollAsync(int courseId, string studentEmail, CancellationToken ct = default);
    Task<IReadOnlyList<EnrollmentDto>> GetForStudentAsync(string studentEmail, CancellationToken ct = default);
    Task<EnrollmentDetailDto?> GetDetailAsync(int id, CancellationToken ct = default);
    Task<IReadOnlySet<int>> GetEnrolledCourseIdsAsync(string studentEmail, CancellationToken ct = default);
}
