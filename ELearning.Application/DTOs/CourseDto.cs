using ELearning.Domain.Entities;
using System.ComponentModel.DataAnnotations;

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
    [Required]
    [StringLength(200, MinimumLength = 4)]
    public string Title { get; set; } = default!;

    [Required]
    [StringLength(3000)]
    public string Description { get; set; } = default!;

    [Url]
    public string? ImageUrl { get; set; }

    [Range(0, 100000)]
    public decimal Price { get; set; } = 0;

    [Range(1, 10000)]
    public int? MaxStudents { get; set; } = 1;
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
