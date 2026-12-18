using ELearning.Application.DTOs;
using ELearning.Application.Interfaces;
using ELearning.Application.Mappings;
using ELearning.Application.Services;
using ELearning.Infrastructure.Data;
using ELearning.Infrastructure.Data.Seeding;
using ELearning.Infrastructure.Services;
using ELearning.Infrastructure.UnitOfWork;
using ELearning.Presentation;
using ELearning.Presentation.Endpoints;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using Radzen;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets<Program>();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var connectionString = builder.Configuration["DefaultDBConnection"]
     ?? throw new InvalidOperationException("Database connection string is not configured.");
builder.Services.AddDbContext<ELearningDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

// Add application services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IDataSeeder, DataSeeder>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ILessonService, LessonService>();
builder.Services.AddScoped<ILessonProgressService, LessonProgressService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IFileStorageService>(
    _ => new FileStorageService(Path.Combine(builder.Environment.WebRootPath, "uploads")));

// Add Radzen components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options => options.DetailedErrors = true);

// Add Radzen services
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/access-denied";
    options.Cookie.Name = "ELearning.AuthCookie";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.Path = "/";
    options.Cookie.MaxAge = TimeSpan.FromDays(30);
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["GoogleOAuth:ClientId"] ?? "";
    options.ClientSecret = builder.Configuration["GoogleOAuth:ClientSecret"] ?? "";
    options.CallbackPath = "/signin-google";
    options.CorrelationCookie.SameSite = SameSiteMode.Lax;
    options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

    options.Events.OnRedirectToAuthorizationEndpoint = context =>
    {
        var separator = context.RedirectUri.Contains('?') ? '&' : '?';
        context.Response.Redirect(
        $"{context.RedirectUri}{separator}prompt=select_account");

        return Task.CompletedTask;
    };

    options.Events.OnCreatingTicket = async context =>
    {
        var principal = context.Principal;
        var email = principal?.FindFirst(ClaimTypes.Email)?.Value;

        if (string.IsNullOrEmpty(email))
            return;

        var userService = context.HttpContext.RequestServices
            .GetRequiredService<IUserService>();

        var user = await userService.SignInWithGoogleAsync(new GoogleUserDto
        {
            Email = email,
            FirstName = principal!.FindFirst(ClaimTypes.GivenName)?.Value ?? string.Empty,
            LastName = principal.FindFirst(ClaimTypes.Surname)?.Value ?? string.Empty,
            Picture = principal.FindFirst("picture")?.Value,
            GoogleId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty
        });

        // Add the user's role as a claim to the principal
        principal.Identities.FirstOrDefault()?
            .AddClaim(new Claim(ClaimTypes.Role, user.Role.ToString()));
    };

    options.SaveTokens = true;
});

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
    await seeder.SeedAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAuthEndpoints();
app.MapAdminEndpoints();

await app.RunAsync();
