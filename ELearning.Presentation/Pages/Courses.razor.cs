using ELearning.Application.DTOs;
using ELearning.Domain.Entities;
using Radzen;

namespace ELearning.Presentation.Pages;

public partial class Courses
{
    private List<CourseDto>? courses;

    protected override async Task OnInitializedAsync()
    {
        await LoadCourses();
    }

    private async Task LoadCourses()
    {
        try
        {
            var courseEntities = await UnitOfWork.Courses.GetAllActiveAsync();
            // TODO: Map to DTO using AutoMapper
            courses = new List<CourseDto>();
            foreach (var course in courseEntities.Where(c => c.Status == CourseStatus.Published))
            {
                courses.Add(new CourseDto
                {
                    Id = course.Id,
                    Title = course.Title,
                    Description = course.Description,
                    Price = course.Price,
                    Status = course.Status,
                    InstructorId = course.InstructorId,
                    InstructorName = course.Instructor != null ? $"{course.Instructor.FirstName} {course.Instructor.LastName}" : "Unknown",
                    LessonCount = course.Lessons.Count(l => !l.IsDeleted),
                    EnrollmentCount = course.Enrollments.Count(e => !e.IsDeleted && e.Status == EnrollmentStatus.Active)
                });
            }
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage { Severity = NotificationSeverity.Error, Summary = "Error", Detail = ex.Message });
        }
    }

    private void CreateNewCourse()
    {
        NavigationManager.NavigateTo("/create-course");
    }

    private void ViewCourse(int courseId)
    {
        NavigationManager.NavigateTo($"/course/{courseId}");
    }

    private async Task EnrollCourse(int courseId)
    {
        try
        {
            // TODO: Implement enrollment logic
            NotificationService.Notify(new NotificationMessage { Severity = NotificationSeverity.Success, Summary = "Success", Detail = "Enrolled successfully!" });
            await LoadCourses();
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage { Severity = NotificationSeverity.Error, Summary = "Error", Detail = ex.Message });
        }
    }
}
