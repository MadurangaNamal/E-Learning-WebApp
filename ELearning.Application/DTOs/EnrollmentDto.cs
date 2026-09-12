using ELearning.Domain.Entities;

namespace ELearning.Application.DTOs;

/// <summary>
/// Base Enrollment DTO
/// </summary>
public class EnrollmentDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string? StudentName { get; set; }
    public int CourseId { get; set; }
    public string? CourseName { get; set; }
    public DateTime EnrolledAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public EnrollmentStatus Status { get; set; }
    public decimal? GradePercentage { get; set; }
}

/// <summary>
/// Create Enrollment DTO
/// </summary>
public class CreateEnrollmentDto
{
    public required int CourseId { get; set; }
}

/// <summary>
/// Enrollment detail DTO
/// </summary>
public class EnrollmentDetailDto : EnrollmentDto
{
    public List<LessonWithProgressDto> Lessons { get; set; } = new();
    public int CompletedLessonCount { get; set; }
    public int TotalLessonCount { get; set; }
    public int ProgressPercentage { get; set; }
}
