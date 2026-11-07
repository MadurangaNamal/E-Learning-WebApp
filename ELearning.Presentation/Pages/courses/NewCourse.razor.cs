using ELearning.Application.DTOs;
using Radzen;
using System.Security.Claims;

namespace ELearning.Presentation.Pages.courses;

public partial class NewCourse
{
    private CreateCourseDto model = new();
    private bool isSaving;
    private string instructorEmail = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        instructorEmail = authState.User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
    }

    public async Task OnValidSubmit()
    {
        if (string.IsNullOrEmpty(instructorEmail))
        {
            Notify(NotificationSeverity.Error, "Error", "Could not determine your email address.");
            return;
        }

        isSaving = true;

        try
        {
            await CourseService.CreateAsync(model, instructorEmail);

            Notify(NotificationSeverity.Success, "Success", "Course created as a draft.");
            NavigationManager.NavigateTo("/courses");
        }
        catch (UnauthorizedAccessException ex)
        {
            Notify(NotificationSeverity.Warning, "Not Allowed", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Notify(NotificationSeverity.Warning, "Cannot Create Course", ex.Message);
        }
        catch (Exception ex)
        {
            Notify(NotificationSeverity.Error, "Error", ex.Message);
        }
        finally
        {
            isSaving = false;
            StateHasChanged();
        }
    }

    private void Cancel() => NavigationManager.NavigateTo("/courses");

    private void Notify(NotificationSeverity severity, string summary, string detail) =>
        NotificationService.Notify(new NotificationMessage
        {
            Severity = severity,
            Summary = summary,
            Detail = detail,
            Duration = 4000
        });
}
