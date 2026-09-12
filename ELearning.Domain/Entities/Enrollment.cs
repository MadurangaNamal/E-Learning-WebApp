using ELearning.Domain.Common;

namespace ELearning.Domain.Entities;

/// <summary>
/// Enrollment entity representing student enrollment in a course
/// </summary>
public class Enrollment : BaseEntity
{
    public required int StudentId { get; set; }
    public required int CourseId { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
    public decimal? GradePercentage { get; set; }

    // Navigation properties
    public virtual User? Student { get; set; }
    public virtual Course? Course { get; set; }
    public virtual ICollection<LessonProgress> LessonProgress { get; set; } = new List<LessonProgress>();
}

public enum EnrollmentStatus
{
    Active = 0,
    Completed = 1,
    Dropped = 2
}
