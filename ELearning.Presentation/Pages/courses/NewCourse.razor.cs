using ELearning.Application.DTOs;
using ELearning.Application.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Radzen;
using System.Security.Claims;

namespace ELearning.Presentation.Pages.courses;

public partial class NewCourse
{
    private CreateCourseDto model = new();
    private bool isSaving;
    private string instructorEmail = string.Empty;

    private static readonly string[] FieldOrder =
    {
        nameof(CreateCourseDto.Title),
        nameof(CreateCourseDto.Description)
    };

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        instructorEmail = authState.User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
    }

    private void OnCoverUploaded(StoredFileInfo file)
    {
        model.ImageUrl = file.Url;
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

    private async Task HandleInvalid(EditContext context)
    {
        foreach (var field in FieldOrder)
        {
            var identifier = new FieldIdentifier(model, field);

            if (context.GetValidationMessages(identifier).Any())
            {
                await JS.InvokeVoidAsync("formFocus.focusSelector", $"#field-{field} input");
                return;
            }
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
