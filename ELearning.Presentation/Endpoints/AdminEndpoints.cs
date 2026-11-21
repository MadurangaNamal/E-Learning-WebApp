using ELearning.Application.Services;
using ELearning.Domain.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace ELearning.Presentation.Endpoints;

public static class AdminEndpoints
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/admin", (HttpContext http) =>
        {
            var isAdmin = http.User.Identity?.IsAuthenticated == true
                          && http.User.IsInRole(UserRole.Admin.ToString());

            return Results.Redirect(isAdmin ? "/" : "/admin/login");
        });

        app.MapGet("/admin/login", (IWebHostEnvironment env) =>
            Results.File(Path.Combine(env.WebRootPath, "admin", "login.html"), "text/html"));

        app.MapPost("/admin/login", AdminLoginAsync);

        return app;
    }

    private static async Task<IResult> AdminLoginAsync(HttpContext http, IUserService userService)
    {
        var form = await http.Request.ReadFormAsync(http.RequestAborted);

        var username = form["username"].ToString().Trim();
        var password = form["password"].ToString();

        var user = await userService.ValidateAdminLoginAsync(username, password, http.RequestAborted);

        if (user is null)
            return Results.Redirect("/admin/login?error=1");

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, UserRole.Admin.ToString())
        }, CookieAuthenticationDefaults.AuthenticationScheme);

        await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });

        return Results.Redirect("/");
    }
}
