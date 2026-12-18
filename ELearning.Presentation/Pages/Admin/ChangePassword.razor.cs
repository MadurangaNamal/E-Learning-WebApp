using ELearning.Application.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Radzen;
using System.Security.Claims;

namespace ELearning.Presentation.Pages.Admin;

public partial class ChangePassword
{
    private ChangePasswordModel model = new();
    private bool isSaving;
    private string email = string.Empty;
    private static readonly string[] FieldOrder =
    {
        nameof(ChangePasswordModel.CurrentPassword),
        nameof(ChangePasswordModel.NewPassword),
        nameof(ChangePasswordModel.ConfirmPassword)
    };


    protected override async Task OnInitializedAsync()
    {
        var state = await AuthStateProvider.GetAuthenticationStateAsync();
        email = state.User.Identity.IsAuthenticated ? state.User.FindFirst(ClaimTypes.Email)?.Value : string.Empty;
    }

    private async Task SavePasswordAsync()
    {
        isSaving = true;

        try
        {
            await UserService.ChangePasswordAsync(email, model.CurrentPassword, model.NewPassword);
            model = new();

            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Saved",
                Detail = "Your password has been updated.",
                Duration = 4000
            });
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Warning,
                Summary = "Cannot change password",
                Detail = ex.Message,
                Duration = 4000
            });
        }
        finally
        {
            isSaving = false;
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
}
