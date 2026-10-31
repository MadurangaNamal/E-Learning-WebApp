using ELearning.Application.DTOs;
using ELearning.Application.Services;
using Microsoft.AspNetCore.Components;
using Radzen;
using System.Security.Claims;

namespace ELearning.Presentation.Pages.courses;

public partial class Courses
{
    [Inject]
    private ICourseService courseService { get; set; } = default!;

    [Inject]
    private IEnrollmentService enrollmentService { get; set; } = default!;
    private IReadOnlyList<CourseDto>? courses;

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
            courses = await courseService.GetPublishedCoursesAsync();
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
            await enrollmentService.EnrollAsync(courseId, currentUserEmail);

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
