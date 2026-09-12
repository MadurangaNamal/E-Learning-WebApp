using ELearning.Application.Interfaces;
using ELearning.Application.Mappings;
using ELearning.Infrastructure.Data;
using ELearning.Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ELearningDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

// Add application services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add Radzen services
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();

// Add Authentication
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
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["GoogleOAuth:ClientId"] ?? "";
    options.ClientSecret = builder.Configuration["GoogleOAuth:ClientSecret"] ?? "";
});

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ELearningDbContext>();
    context.Database.Migrate();
    SeedData(context);
}

// Configure the HTTP request pipeline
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

app.MapRazorComponents<ELearning.Presentation.App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/login", async (HttpContext context, string? provider) =>
{
    if (string.IsNullOrEmpty(provider))
    {
        // Just serve the login page (Blazor will handle it)
        return;
    }

    if (provider.ToLower() == "google")
    {
        await context.ChallengeAsync(GoogleDefaults.AuthenticationScheme,
            new Microsoft.AspNetCore.Authentication.AuthenticationProperties
            {
                RedirectUri = "/"
            });
    }
});

app.MapGet("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    context.Response.Redirect("/");
});

app.Run();

static void SeedData(ELearningDbContext context)
{
    if (!context.Users.Any())
    {
        // Seed initial data
        context.Users.Add(new ELearning.Domain.Entities.User
        {
            Email = "instructor@example.com",
            FirstName = "John",
            LastName = "Doe",
            Role = ELearning.Domain.Entities.UserRole.Instructor,
            IsActive = true
        });

        context.SaveChanges();
    }
}
