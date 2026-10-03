using AutoMapper;
using ELearning.Application.DTOs;
using ELearning.Domain.Entities;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace ELearning.Presentation.Pages;

public partial class Courses
{
    [Inject]
    private IMapper Mapper { get; set; } = default!;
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
            var published = courseEntities
                .Where(c => c.Status == CourseStatus.Published)
                .ToList();
            courses = Mapper.Map<List<CourseDto>>(published);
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
            // TODO: Implement enrollment logic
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
