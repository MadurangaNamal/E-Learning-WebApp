using ELearning.Domain.Common;

namespace ELearning.Domain.Entities;

/// <summary>
/// Lesson entity representing individual lessons within a course
/// </summary>
public class Lesson : BaseEntity
{
    public required string Title { get; set; }
    public required string Content { get; set; }
    public string? VideoUrl { get; set; }
    public required int CourseId { get; set; }
    public int OrderIndex { get; set; }
    public int DurationMinutes { get; set; } = 0;

    // Navigation properties
    public virtual Course? Course { get; set; }
    public virtual ICollection<LessonProgress> StudentProgress { get; set; } = new List<LessonProgress>();
}
