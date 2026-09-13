using ELearning.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Infrastructure.Data.Seeding;

public class DataSeeder : IDataSeeder
{
    private readonly ELearningDbContext _dbContext;

    public DataSeeder(ELearningDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SeedAsync()
    {
        try
        {
            // Ensure database is created
            await _dbContext.Database.MigrateAsync();

            await SeedUsersAsync();
            await SeedCoursesAsync();
            await SeedLessonsAsync();
            await SeedEnrollmentsAsync();

            Console.WriteLine("✓ Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Error during database seeding: {ex.Message}");
            throw;
        }
    }


    private async Task SeedUsersAsync()
    {
        // Check if users already exist
        if (await _dbContext.Users.AnyAsync())
            return;

        Console.WriteLine("Seeding users...");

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

        Console.WriteLine($"  ✓ Seeded {users.Count} users");
    }

    private async Task SeedCoursesAsync()
    {
        // Check if courses already exist
        if (await _dbContext.Courses.AnyAsync())
            return;

        Console.WriteLine("Seeding courses...");

        var instructors = await _dbContext.Users
            .Where(u => u.Role == UserRole.Instructor)
            .ToListAsync();

        if (!instructors.Any())
        {
            Console.WriteLine("  ⚠ No instructors found. Skipping course seeding.");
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

        Console.WriteLine($"  ✓ Seeded {courses.Count} courses");
    }

    private async Task SeedLessonsAsync()
    {
        // Check if lessons already exist
        if (await _dbContext.Lessons.AnyAsync())
            return;

        Console.WriteLine("Seeding lessons...");

        var courses = await _dbContext.Courses
            .Where(c => c.Status == CourseStatus.Published)
            .ToListAsync();

        if (!courses.Any())
        {
            Console.WriteLine("  ⚠ No courses found. Skipping lesson seeding.");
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

        Console.WriteLine($"  ✓ Seeded {lessons.Count} lessons");
    }

    private async Task SeedEnrollmentsAsync()
    {
        // Check if enrollments already exist
        if (await _dbContext.Enrollments.AnyAsync())
            return;

        Console.WriteLine("Seeding enrollments...");

        var students = await _dbContext.Users
            .Where(u => u.Role == UserRole.Student)
            .ToListAsync();

        var publishedCourses = await _dbContext.Courses
            .Where(c => c.Status == CourseStatus.Published)
            .ToListAsync();

        if (!students.Any() || !publishedCourses.Any())
        {
            Console.WriteLine("  ⚠ No students or courses found. Skipping enrollment seeding.");
            return;
        }

        var enrollments = new List<Enrollment>();

        // Enroll first 2 students in first course
        for (int i = 0; i < Math.Min(2, students.Count); i++)
        {
            enrollments.Add(new Enrollment
            {
                StudentId = students[i].Id,
                CourseId = publishedCourses[0].Id,
                Status = EnrollmentStatus.Active,
                EnrolledAt = DateTime.UtcNow.AddDays(-10),
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            });
        }

        // Enroll students 2 and 3 in second course
        if (publishedCourses.Count > 1)
        {
            for (int i = 1; i < Math.Min(3, students.Count); i++)
            {
                enrollments.Add(new Enrollment
                {
                    StudentId = students[i].Id,
                    CourseId = publishedCourses[1].Id,
                    Status = EnrollmentStatus.Active,
                    EnrolledAt = DateTime.UtcNow.AddDays(-5),
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                });
            }
        }

        // Enroll some students in third course
        if (publishedCourses.Count > 2)
        {
            for (int i = 0; i < Math.Min(3, students.Count); i++)
            {
                enrollments.Add(new Enrollment
                {
                    StudentId = students[i].Id,
                    CourseId = publishedCourses[2].Id,
                    Status = EnrollmentStatus.Active,
                    EnrolledAt = DateTime.UtcNow.AddDays(-3),
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                });
            }
        }

        await _dbContext.Enrollments.AddRangeAsync(enrollments);
        await _dbContext.SaveChangesAsync();

        Console.WriteLine($"  ✓ Seeded {enrollments.Count} enrollments");

        // Seed lesson progress for first enrollment
        await SeedLessonProgressAsync();
    }

    private async Task SeedLessonProgressAsync()
    {
        // Check if lesson progress already exists
        if (await _dbContext.LessonProgresses.AnyAsync())
            return;

        Console.WriteLine("Seeding lesson progress...");

        var enrollments = await _dbContext.Enrollments
            .Include(e => e.Course)
            .ThenInclude(c => c.Lessons)
            .ToListAsync();

        var progressRecords = new List<LessonProgress>();

        // Add progress for first enrollment
        if (enrollments.Any())
        {
            var firstEnrollment = enrollments.First();
            if (firstEnrollment.Course?.Lessons.Any() == true)
            {
                var lessons = firstEnrollment.Course.Lessons.ToList();

                // Mark first 2 lessons as completed
                for (int i = 0; i < Math.Min(2, lessons.Count); i++)
                {
                    progressRecords.Add(new LessonProgress
                    {
                        EnrollmentId = firstEnrollment.Id,
                        LessonId = lessons[i].Id,
                        IsCompleted = true,
                        CompletedAt = DateTime.UtcNow.AddDays(-(2 - i)),
                        ViewCount = 3,
                        CreatedAt = DateTime.UtcNow.AddDays(-(2 - i))
                    });
                }

                // Mark 3rd lesson as in progress (viewed but not completed)
                if (lessons.Count > 2)
                {
                    progressRecords.Add(new LessonProgress
                    {
                        EnrollmentId = firstEnrollment.Id,
                        LessonId = lessons[2].Id,
                        IsCompleted = false,
                        CompletedAt = null,
                        ViewCount = 1,
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    });
                }
            }
        }

        if (progressRecords.Any())
        {
            await _dbContext.LessonProgresses.AddRangeAsync(progressRecords);
            await _dbContext.SaveChangesAsync();
            Console.WriteLine($"  ✓ Seeded {progressRecords.Count} lesson progress records");
        }
    }

}
