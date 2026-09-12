using ELearning.Domain.Common;

namespace ELearning.Domain.Entities;

/// <summary>
/// Course entity representing a training course
/// </summary>
public class Course : BaseEntity
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public string? ImageUrl { get; set; }
    public required int InstructorId { get; set; }
    public CourseStatus Status { get; set; } = CourseStatus.Draft;
    public decimal Price { get; set; } = 0;
    public int? MaxStudents { get; set; }

    // Navigation properties
    public virtual User? Instructor { get; set; }
    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public enum CourseStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}
