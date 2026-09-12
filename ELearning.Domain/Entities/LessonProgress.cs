using ELearning.Domain.Common;

namespace ELearning.Domain.Entities;

/// <summary>
/// LessonProgress entity tracking student progress on individual lessons
/// </summary>
public class LessonProgress : BaseEntity
{
    public required int EnrollmentId { get; set; }
    public required int LessonId { get; set; }
    public bool IsCompleted { get; set; } = false;
    public DateTime? CompletedAt { get; set; }
    public int ViewCount { get; set; } = 0;

    // Navigation properties
    public virtual Enrollment? Enrollment { get; set; }
    public virtual Lesson? Lesson { get; set; }
}
