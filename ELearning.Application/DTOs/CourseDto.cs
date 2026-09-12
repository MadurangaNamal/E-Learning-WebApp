using ELearning.Domain.Entities;

namespace ELearning.Application.DTOs;

/// <summary>
/// Base Course DTO
/// </summary>
public class CourseDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public string? ImageUrl { get; set; }
    public int InstructorId { get; set; }
    public string? InstructorName { get; set; }
    public CourseStatus Status { get; set; }
    public decimal Price { get; set; }
    public int? MaxStudents { get; set; }
    public int LessonCount { get; set; }
    public int EnrollmentCount { get; set; }
}

/// <summary>
/// Create Course DTO
/// </summary>
public class CreateCourseDto
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; } = 0;
    public int? MaxStudents { get; set; }
}

/// <summary>
/// Update Course DTO
/// </summary>
public class UpdateCourseDto
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public int? MaxStudents { get; set; }
    public CourseStatus Status { get; set; }
}

/// <summary>
/// Course detail DTO with lessons
/// </summary>
public class CourseDetailDto : CourseDto
{
    public List<LessonDto> Lessons { get; set; } = new();
}
