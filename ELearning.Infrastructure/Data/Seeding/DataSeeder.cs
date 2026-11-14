using ELearning.Domain.Entities;
using ELearning.Domain.Enums;
using ELearning.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ELearning.Infrastructure.Data.Seeding;

public class DataSeeder : IDataSeeder
{
    private const string AdminEmail = "adminuser@elearning.com";
    private const string AdminUsername = "admin";
    private const string InitialPassword = "Admin@elearning2026!"; // Initial password only.

    private readonly ELearningDbContext _dbContext;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(ELearningDbContext dbContext, ILogger<DataSeeder> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            // Ensure database is created
            await _dbContext.Database.MigrateAsync();

            await SeedAdminUserAsync();
            await SeedUsersAsync();
            await SeedCoursesAsync();
            await SeedLessonsAsync();

            _logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during database seeding");
            throw;
        }
    }

    private async Task SeedAdminUserAsync()
    {
        var admin = await _dbContext.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == AdminEmail);

        _logger.LogInformation("Seeding admin user...");

        if (admin is null)
        {
            _dbContext.Users.Add(new User
            {
                Email = AdminEmail,
                FirstName = "System",
                LastName = "Admin",
                UserName = AdminUsername,
                PasswordHash = PasswordHelper.Hash(InitialPassword),
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            admin.UserName ??= AdminUsername;
            admin.PasswordHash ??= PasswordHelper.Hash(InitialPassword);
            admin.Role = UserRole.Admin;
            admin.IsActive = true;
        }

        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Admin user seeded/updated successfully");
    }


    private async Task SeedUsersAsync()
    {
        // Check if users already exist
        if (await _dbContext.Users.AnyAsync())
            return;

        _logger.LogInformation("Seeding users...");

        var users = new List<User>
        {
            // Admin user
            new User
            {
                Email = "admin@elearning.com",
                FirstName = "Admin",
                LastName = "User",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },

            // Instructor users
            new User
            {
                Email = "instructor1@elearning.com",
                FirstName = "John",
                LastName = "Doe",
                Role = UserRole.Instructor,
                IsActive = true,
                ProfileImageUrl = "https://via.placeholder.com/150?text=John+Doe",
                CreatedAt = DateTime.UtcNow
            },

            new User
            {
                Email = "instructor2@elearning.com",
                FirstName = "Jane",
                LastName = "Smith",
                Role = UserRole.Instructor,
                IsActive = true,
                ProfileImageUrl = "https://via.placeholder.com/150?text=Jane+Smith",
                CreatedAt = DateTime.UtcNow
            },

            // Student users
            new User
            {
                Email = "student1@elearning.com",
                FirstName = "Alice",
                LastName = "Johnson",
                Role = UserRole.Student,
                IsActive = true,
                ProfileImageUrl = "https://via.placeholder.com/150?text=Alice+Johnson",
                CreatedAt = DateTime.UtcNow
            },

            new User
            {
                Email = "student2@elearning.com",
                FirstName = "Bob",
                LastName = "Williams",
                Role = UserRole.Student,
                IsActive = true,
                ProfileImageUrl = "https://via.placeholder.com/150?text=Bob+Williams",
                CreatedAt = DateTime.UtcNow
            },

            new User
            {
                Email = "student3@elearning.com",
                FirstName = "Carol",
                LastName = "Brown",
                Role = UserRole.Student,
                IsActive = true,
                ProfileImageUrl = "https://via.placeholder.com/150?text=Carol+Brown",
                CreatedAt = DateTime.UtcNow
            },

            new User
            {
                Email = "student4@elearning.com",
                FirstName = "David",
                LastName = "Miller",
                Role = UserRole.Student,
                IsActive = true,
                ProfileImageUrl = "https://via.placeholder.com/150?text=David+Miller",
                CreatedAt = DateTime.UtcNow
            }
        };

        await _dbContext.Users.AddRangeAsync(users);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Seeded {UserCount} users", users.Count);
    }

    private async Task SeedCoursesAsync()
    {
        // Check if courses already exist
        if (await _dbContext.Courses.AnyAsync())
            return;

        _logger.LogInformation("Seeding courses...");

        var instructors = await _dbContext.Users
            .Where(u => u.Role == UserRole.Instructor)
            .ToListAsync();

        if (!instructors.Any())
        {
            _logger.LogWarning("No instructors found. Skipping course seeding.");
            return;
        }

        var courses = new List<Course>
        {
            // Published course by instructor 1
            new Course
            {
                Title = "Introduction to C#",
                Description = "Learn the basics of C# programming language. This course covers variables, data types, control flow, and object-oriented programming concepts.",
                ImageUrl = "https://via.placeholder.com/300x200?text=C%23+Basics",
                InstructorId = instructors[0].Id,
                Status = CourseStatus.Published,
                Price = 49.99m,
                MaxStudents = 30,
                CreatedAt = DateTime.UtcNow
            },

            // Published course by instructor 2
            new Course
            {
                Title = "Advanced .NET Development",
                Description = "Master advanced .NET development techniques including dependency injection, entity framework, and design patterns.",
                ImageUrl = "https://via.placeholder.com/300x200?text=.NET+Advanced",
                InstructorId = instructors[1].Id,
                Status = CourseStatus.Published,
                Price = 79.99m,
                MaxStudents = 25,
                CreatedAt = DateTime.UtcNow
            },

            // Draft course
            new Course
            {
                Title = "Web Development with ASP.NET Core",
                Description = "Build modern web applications using ASP.NET Core. Learn Razor Pages, MVC, and Entity Framework.",
                ImageUrl = "https://via.placeholder.com/300x200?text=ASP.NET+Core",
                InstructorId = instructors[0].Id,
                Status = CourseStatus.Draft,
                Price = 59.99m,
                MaxStudents = 30,
                CreatedAt = DateTime.UtcNow
            },

            // Another published course
            new Course
            {
                Title = "Blazor Full Stack Development",
                Description = "Create full-stack web applications using Blazor. Learn component development, state management, and database integration.",
                ImageUrl = "https://via.placeholder.com/300x200?text=Blazor",
                InstructorId = instructors[1].Id,
                Status = CourseStatus.Published,
                Price = 69.99m,
                MaxStudents = 20,
                CreatedAt = DateTime.UtcNow
            }
        };

        await _dbContext.Courses.AddRangeAsync(courses);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Seeded {CourseCount} courses", courses.Count);
    }

    private async Task SeedLessonsAsync()
    {
        // Check if lessons already exist
        if (await _dbContext.Lessons.AnyAsync())
            return;

        _logger.LogInformation("Seeding lessons...");

        var courses = await _dbContext.Courses
            .Where(c => c.Status == CourseStatus.Published)
            .ToListAsync();

        if (!courses.Any())
        {
            _logger.LogWarning("No courses found. Skipping lesson seeding.");
            return;
        }

        var lessons = new List<Lesson>();

        // Lessons for "Introduction to C#" course
        var csharpCourse = courses.FirstOrDefault(c => c.Title.Contains("C#"));
        if (csharpCourse != null)
        {
            lessons.AddRange(new List<Lesson>
            {
                new Lesson
                {
                    CourseId = csharpCourse.Id,
                    Title = "Course Overview and Setup",
                    Content = "Introduction to the course, what you'll learn, and how to set up your development environment with Visual Studio.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+1",
                    OrderIndex = 1,
                    DurationMinutes = 15,
                    CreatedAt = DateTime.UtcNow
                },

                new Lesson
                {
                    CourseId = csharpCourse.Id,
                    Title = "Variables and Data Types",
                    Content = "Learn about different data types in C# and how to declare and initialize variables. Understand boxing and unboxing.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+2",
                    OrderIndex = 2,
                    DurationMinutes = 25,
                    CreatedAt = DateTime.UtcNow
                },

                new Lesson
                {
                    CourseId = csharpCourse.Id,
                    Title = "Control Flow Statements",
                    Content = "Master if-else, switch statements, loops (for, while, do-while), and understand control flow in C#.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+3",
                    OrderIndex = 3,
                    DurationMinutes = 30,
                    CreatedAt = DateTime.UtcNow
                },

                new Lesson
                {
                    CourseId = csharpCourse.Id,
                    Title = "Object-Oriented Programming Basics",
                    Content = "Introduction to OOP concepts including classes, objects, inheritance, polymorphism, and encapsulation.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+4",
                    OrderIndex = 4,
                    DurationMinutes = 40,
                    CreatedAt = DateTime.UtcNow
                }
            });
        }

        // Lessons for "Advanced .NET Development" course
        var advancedCourse = courses.FirstOrDefault(c => c.Title.Contains("Advanced"));
        if (advancedCourse != null)
        {
            lessons.AddRange(new List<Lesson>
            {
                new Lesson
                {
                    CourseId = advancedCourse.Id,
                    Title = "Dependency Injection Pattern",
                    Content = "Understand dependency injection, service lifetimes, and how to configure DI containers in .NET.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+1",
                    OrderIndex = 1,
                    DurationMinutes = 35,
                    CreatedAt = DateTime.UtcNow
                },

                new Lesson
                {
                    CourseId = advancedCourse.Id,
                    Title = "Entity Framework Core",
                    Content = "Master Entity Framework Core for data access. Learn migrations, querying, and best practices.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+2",
                    OrderIndex = 2,
                    DurationMinutes = 45,
                    CreatedAt = DateTime.UtcNow
                },

                new Lesson
                {
                    CourseId = advancedCourse.Id,
                    Title = "Design Patterns in .NET",
                    Content = "Explore design patterns like Repository, Unit of Work, Singleton, Factory, and Strategy patterns.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+3",
                    OrderIndex = 3,
                    DurationMinutes = 50,
                    CreatedAt = DateTime.UtcNow
                }
            });
        }

        // Lessons for "Blazor Full Stack Development" course
        var blazorCourse = courses.FirstOrDefault(c => c.Title.Contains("Blazor"));
        if (blazorCourse != null)
        {
            lessons.AddRange(new List<Lesson>
            {
                new Lesson
                {
                    CourseId = blazorCourse.Id,
                    Title = "Blazor Basics and Project Setup",
                    Content = "Introduction to Blazor, understanding Server vs WebAssembly hosting models, and project setup.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+1",
                    OrderIndex = 1,
                    DurationMinutes = 20,
                    CreatedAt = DateTime.UtcNow
                },

                new Lesson
                {
                    CourseId = blazorCourse.Id,
                    Title = "Building Reusable Components",
                    Content = "Create reusable Blazor components, understand component parameters, and event handling.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+2",
                    OrderIndex = 2,
                    DurationMinutes = 35,
                    CreatedAt = DateTime.UtcNow
                },

                new Lesson
                {
                    CourseId = blazorCourse.Id,
                    Title = "State Management and Forms",
                    Content = "Manage component state, handle form submissions, validation, and data binding in Blazor.",
                    VideoUrl = "https://via.placeholder.com/640x360?text=Lesson+3",
                    OrderIndex = 3,
                    DurationMinutes = 40,
                    CreatedAt = DateTime.UtcNow
                }
            });
        }

        await _dbContext.Lessons.AddRangeAsync(lessons);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Seeded {LessonCount} lessons", lessons.Count);
    }
}
