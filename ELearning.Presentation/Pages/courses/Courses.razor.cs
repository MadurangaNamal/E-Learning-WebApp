using ELearning.Application.DTOs;
using Microsoft.AspNetCore.Components;
using Radzen;
using System.Security.Claims;

namespace ELearning.Presentation.Pages.courses;

public partial class Courses
{
    private IReadOnlyList<CourseDto>? courses;
    private IReadOnlySet<int> enrolledIds = new HashSet<int>();
    private string currentUserEmail = default!;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;

        currentUserEmail = user.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;

        if (string.IsNullOrEmpty(currentUserEmail))
            throw new InvalidOperationException("Could not determine your email address.");

        await LoadCourses();
    }

    private async Task LoadCourses()
    {
        try
        {
            courses = await CourseService.GetPublishedCoursesAsync();

            if (!string.IsNullOrEmpty(currentUserEmail))
                enrolledIds = await EnrollmentService.GetEnrolledCourseIdsAsync(currentUserEmail);
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Error",
                Detail = ex.Message
            });
        }
    }

    private void CreateNewCourse()
    {
        NavigationManager.NavigateTo("/courses/create-course");
    }

    private void ViewCourse(int courseId)
    {
        NavigationManager.NavigateTo($"/courses/course/{courseId}");
    }

    private async Task EnrollCourse(int courseId)
    {
        try
        {
            await EnrollmentService.EnrollAsync(courseId, currentUserEmail);

            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Success",
                Detail = "Enrolled successfully!"
            });

            await LoadCourses();
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Error",
                Detail = ex.Message
            });
        }
    }
}
