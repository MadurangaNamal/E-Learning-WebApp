namespace ELearning.Application.DTOs;

/// <summary>
/// Base Lesson DTO
/// </summary>
public class LessonDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public string? VideoUrl { get; set; }
    public int CourseId { get; set; }
    public int OrderIndex { get; set; }
    public int DurationMinutes { get; set; }
}

/// <summary>
/// Create Lesson DTO
/// </summary>
public class CreateLessonDto
{
    public required string Title { get; set; }
    public required string Content { get; set; }
    public string? VideoUrl { get; set; }
    public int OrderIndex { get; set; }
    public int DurationMinutes { get; set; } = 0;
}

/// <summary>
/// Update Lesson DTO
/// </summary>
public class UpdateLessonDto
{
    public required string Title { get; set; }
    public required string Content { get; set; }
    public string? VideoUrl { get; set; }
    public int OrderIndex { get; set; }
    public int DurationMinutes { get; set; }
}

/// <summary>
/// Lesson with progress DTO
/// </summary>
public class LessonWithProgressDto : LessonDto
{
    public bool IsCompleted { get; set; }
    public int ViewCount { get; set; }
}
