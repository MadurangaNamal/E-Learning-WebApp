using ELearning.Application.DTOs;
using ELearning.Domain.Enums;
using Radzen;
using System.Security.Claims;

namespace ELearning.Presentation.Pages.Admin;

public partial class Users
{
    private List<UserDto>? users;
    private string currentEmail = string.Empty;
    private readonly IEnumerable<UserRole> roles = Enum.GetValues<UserRole>();

    protected override async Task OnInitializedAsync()
    {
        var state = await AuthStateProvider.GetAuthenticationStateAsync();
        currentEmail = state.User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        await LoadUsers();
    }

    private async Task LoadUsers()
    {
        users = (await UserService.GetAllUsersAsync()).ToList();
    }

    private async Task ChangeRole(UserDto user, UserRole role)
    {
        if (user.Role == role) return;

        try
        {
            await UserService.UpdateRoleAsync(user.Id, role);

            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Updated",
                Detail = $"{user.Email} is now {role}. They must sign in again to apply it.",
                Duration = 4000
            });
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Warning,
                Summary = "Cannot change role",
                Detail = ex.Message,
                Duration = 4000
            });
        }
        await LoadUsers();
    }
}
