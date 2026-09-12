# Getting Started for Developers

This guide helps you quickly grasp the codebase structure and start working on tasks.

**Estimated time:** 1-1.5 hours to feel comfortable with the architecture

## Quick Navigation

| Need | Location | Time |
|------|----------|------|
| Understand architecture | ARCHITECTURE.md | 30 mins |
| Setup locally | SETUP.md | 15 mins |
| Add new feature | ARCHITECTURE.md → "Adding New Features" | 20 mins |
| Fix a bug | Find entity → Find repository → Find service → Fix | 15 mins |
| Write tests | ARCHITECTURE.md → "Testing Strategy" | 15 mins |

## The 3-Layer Dance

Everything follows this flow:

```
Domain (What)  → Application (How)  → Infrastructure (Where)
Entity class   → DTO + Repository   → Database
```

### Example: Understanding Course Management

1. **What (Domain Layer)**
   - File: `Domain/Entities/Course.cs`
   - Contains: Title, Description, InstructorId, Status, Price
   - No logic, just properties

2. **How (Application Layer)**
   - File: `Application/DTOs/CourseDto.cs`
   - File: `Application/Mappings/MappingProfile.cs`
   - Contains: How to transfer Course → CourseDto
   - Mapping rules and DTO structure

3. **Where (Infrastructure Layer)**
   - File: `Infrastructure/Data/ELearningDbContext.cs`
   - Contains: Database table config, relationships, indexes
   - File: `Infrastructure/Repositories/Repository.cs`
   - Contains: GetAllAsync, AddAsync, UpdateAsync, etc.

4. **UI (Presentation Layer)**
   - File: `Presentation/Pages/Courses.razor`
   - Contains: Inject IUnitOfWork → Call UnitOfWork.Courses → Display

## File Location Quick Reference

### Find something by entity type
```
Need to work on: COURSES

1. Find Entity:
   ↓
   Domain/Entities/Course.cs

2. Find Data Transfer Object:
   ↓
   Application/DTOs/CourseDto.cs

3. Find Database Config:
   ↓
   Infrastructure/Data/ELearningDbContext.cs
   (Search for "modelBuilder.Entity<Course>")

4. Find UI Pages:
   ↓
   Presentation/Pages/Courses.razor
```

### Find something by layer
```
Domain Layer:
├── Domain/Common/IEntity.cs
├── Domain/Common/BaseEntity.cs
└── Domain/Entities/*.cs

Application Layer:
├── Application/DTOs/*.cs
├── Application/Interfaces/IRepository.cs
├── Application/Interfaces/IUnitOfWork.cs
├── Application/Mappings/MappingProfile.cs
└── Application/Services/IGenericService.cs

Infrastructure Layer:
├── Infrastructure/Data/ELearningDbContext.cs
├── Infrastructure/Repositories/Repository.cs
└── Infrastructure/UnitOfWork/UnitOfWork.cs

Presentation Layer:
├── Presentation/Program.cs (setup)
├── Presentation/Pages/*.razor (pages)
├── Presentation/Layout/*.razor (layouts)
└── Presentation/appsettings.json (config)
```

## Common Tasks

### Task 1: Display a List of Courses (5 mins)

**Current State:** Courses.razor exists but doesn't load data

**Solution:**

1. **Open** → `Presentation/Pages/Courses.razor`
2. **Find** → `private async Task LoadCourses()`
3. **Look at** → What it currently does
4. **Add code:**
   ```csharp
   private async Task LoadCourses()
   {
       try
       {
           // Get courses from database via UnitOfWork
           var courseEntities = await UnitOfWork.Courses.GetAllActiveAsync();
           
           // Filter published courses
           var published = courseEntities.Where(c => c.Status == CourseStatus.Published);
           
           // Map to DTOs
           courses = new List<CourseDto>();
           foreach (var course in published)
           {
               courses.Add(new CourseDto
               {
                   Id = course.Id,
                   Title = course.Title,
                   Description = course.Description,
                   Price = course.Price,
                   Status = course.Status,
                   // ... map all properties
               });
           }
           
           StateHasChanged(); // Refresh UI
       }
       catch (Exception ex)
       {
           await NotificationService.Open(
               new NotificationMessage 
               { 
                   Severity = NotificationSeverity.Error, 
                   Summary = "Error", 
                   Detail = ex.Message 
               }
           );
       }
   }
   ```

**What Happened:**
- Used `IUnitOfWork` (already injected) → Gets repositories
- Called `.GetAllActiveAsync()` on Courses repository
- Repository executes `WHERE IsDeleted = 0` in database
- Mapped entities to DTOs
- UI bound to DTOs (not raw entities) ✓

### Task 2: Add a New Property to Course (10 mins)

**Goal:** Add "Duration" field to courses

**Step 1: Add to Entity**
```csharp
// Domain/Entities/Course.cs
public class Course : BaseEntity
{
    public required string Title { get; set; }
    public int DurationHours { get; set; }  // ← ADD THIS
    // ... other properties
}
```

**Step 2: Add to DTO**
```csharp
// Application/DTOs/CourseDto.cs
public class CourseDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int DurationHours { get; set; }  // ← ADD THIS
    // ... other properties
}
```

**Step 3: Update Mapping**
```csharp
// Application/Mappings/MappingProfile.cs
// AutoMapper auto-maps matching property names
// If names don't match, add:
CreateMap<Course, CourseDto>()
    .ForMember(dest => dest.DurationHours, 
               opt => opt.MapFrom(src => src.DurationHours));
```

**Step 4: Update Database**
```bash
# Add migration
dotnet ef migrations add AddDurationToCourse `
  --project ELearning.Infrastructure `
  --startup-project ELearning.Presentation

# Apply migration
dotnet ef database update `
  --project ELearning.Infrastructure `
  --startup-project ELearning.Presentation
```

**Step 5: Update UI**
```csharp
// Presentation/Pages/Courses.razor
// In Radzen DataGrid columns:
<RadzenDataGridColumn TItem="CourseDto" Property="DurationHours" Title="Duration (Hours)" />
```

**Done!** Property flows through all layers ✓

### Task 3: Create a New Service (15 mins)

**Goal:** Create service to enroll students in courses

**Step 1: Think about the service**
- What does it do? → Handles student enrollments
- What does it need? → Access to Enrollments, Users, Courses repos
- What does it return? → Success/failure, possibly enrollment data

**Step 2: Create the service interface** (optional but recommended)
```csharp
// Application/Services/IEnrollmentService.cs
public interface IEnrollmentService
{
    Task<EnrollmentDto?> EnrollStudentAsync(int studentId, int courseId);
    Task<EnrollmentDetailDto?> GetEnrollmentDetailAsync(int enrollmentId);
    Task UpdateProgressAsync(int enrollmentId, int lessonId);
}
```

**Step 3: Implement the service**
```csharp
// Application/Services/EnrollmentService.cs
public class EnrollmentService : IEnrollmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EnrollmentService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EnrollmentDto?> EnrollStudentAsync(int studentId, int courseId)
    {
        // Check if already enrolled
        var existing = await _unitOfWork.Enrollments.GetQueryable()
            .FirstOrDefaultAsync(e => e.StudentId == studentId 
                                  && e.CourseId == courseId);
        
        if (existing != null)
            throw new Exception("Already enrolled");

        // Check course exists
        var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
        if (course == null)
            throw new Exception("Course not found");

        // Create enrollment
        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            Status = EnrollmentStatus.Active,
            EnrolledAt = DateTime.UtcNow
        };

        await _unitOfWork.Enrollments.AddAsync(enrollment);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<EnrollmentDto>(enrollment);
    }

    public async Task<EnrollmentDetailDto?> GetEnrollmentDetailAsync(int enrollmentId)
    {
        var enrollment = await _unitOfWork.Enrollments
            .GetByIdAsync(enrollmentId);
        
        if (enrollment == null)
            return null;

        return _mapper.Map<EnrollmentDetailDto>(enrollment);
    }

    public async Task UpdateProgressAsync(int enrollmentId, int lessonId)
    {
        var progress = await _unitOfWork.LessonProgresses
            .GetQueryable()
            .FirstOrDefaultAsync(p => p.EnrollmentId == enrollmentId 
                                 && p.LessonId == lessonId);

        if (progress == null)
        {
            progress = new LessonProgress
            {
                EnrollmentId = enrollmentId,
                LessonId = lessonId,
                IsCompleted = true,
                CompletedAt = DateTime.UtcNow,
                ViewCount = 1
            };
            await _unitOfWork.LessonProgresses.AddAsync(progress);
        }
        else
        {
            progress.ViewCount++;
            progress.IsCompleted = true;
            progress.CompletedAt = DateTime.UtcNow;
            await _unitOfWork.LessonProgresses.UpdateAsync(progress);
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
```

**Step 4: Register service in DI** (Program.cs)
```csharp
// Presentation/Program.cs
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
```

**Step 5: Use in Blazor component**
```csharp
// Presentation/Pages/Courses.razor
@inject IEnrollmentService enrollmentService

private async Task EnrollCourse(int courseId)
{
    try
    {
        // Get current user
        var authState = await AuthenticationStateProvider
            .GetAuthenticationStateAsync();
        var userId = int.Parse(authState.User.FindFirst("uid")?.Value ?? "0");

        // Enroll
        await enrollmentService.EnrollStudentAsync(userId, courseId);
        
        // Show success
        await NotificationService.Open(
            new NotificationMessage 
            { 
                Severity = NotificationSeverity.Success, 
                Summary = "Success", 
                Detail = "Enrolled successfully!" 
            }
        );

        // Refresh data
        await LoadCourses();
    }
    catch (Exception ex)
    {
        await NotificationService.Open(
            new NotificationMessage 
            { 
                Severity = NotificationSeverity.Error, 
                Summary = "Error", 
                Detail = ex.Message 
            }
        );
    }
}
```

**Done!** New service integrated ✓

## Debugging Tips

### See SQL being executed
Add to `ELearningDbContext`:
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.LogTo(Console.WriteLine);
    base.OnConfiguring(optionsBuilder);
}
```

### Check what's in the database
SQL Server Management Studio:
```sql
SELECT * FROM Courses WHERE IsDeleted = 0
SELECT * FROM Users
SELECT * FROM Enrollments
```

### Verify mapping works
Unit test:
```csharp
var course = new Course { Title = "C# Basics" };
var dto = _mapper.Map<CourseDto>(course);
Assert.AreEqual(course.Title, dto.Title);
```

### Check UnitOfWork saves
Add logging:
```csharp
private async Task SaveData()
{
    var changes = await _unitOfWork.SaveChangesAsync();
    Console.WriteLine($"Saved {changes} changes to database");
}
```

## Common Mistakes to Avoid

### ❌ Don't: Query in UI
```csharp
// ❌ WRONG
@inject ELearningDbContext context

var courses = context.Courses.ToList();
```

### ✅ Do: Use IUnitOfWork
```csharp
// ✓ RIGHT
@inject IUnitOfWork unitOfWork

var courses = await unitOfWork.Courses.GetAllAsync();
```

### ❌ Don't: Mix entities and DTOs
```csharp
// ❌ WRONG
<RadzenDataGrid Data="courses">  // courses is List<Course>
```

### ✅ Do: Use DTOs in presentation
```csharp
// ✓ RIGHT
<RadzenDataGrid Data="courseDtos">  // courseDtos is List<CourseDto>
```

### ❌ Don't: Business logic in UI
```csharp
// ❌ WRONG
private async Task Enroll(int courseId)
{
    var enrollment = new Enrollment { ... };
    // Business logic scattered in UI
    if (enrollment.Status == Active)
    {
        // ...
    }
}
```

### ✅ Do: Business logic in services
```csharp
// ✓ RIGHT
@inject EnrollmentService enrollmentService

private async Task Enroll(int courseId)
{
    await enrollmentService.EnrollStudentAsync(studentId, courseId);
}
```

## Project Onboarding Checklist

- [ ] Read this file (Getting Started)
- [ ] Read ARCHITECTURE.md (understand layers)
- [ ] Setup project locally (see SETUP.md)
- [ ] Explore Domain layer (5 mins) - Open `Domain/Entities/User.cs`
- [ ] Explore Application layer (5 mins) - Open `Application/DTOs/UserDto.cs`
- [ ] Explore Infrastructure layer (5 mins) - Open `Infrastructure/Data/ELearningDbContext.cs`
- [ ] Explore Presentation layer (5 mins) - Open `Presentation/Pages/Courses.razor`
- [ ] Run the application and login
- [ ] Try one small task (add a property, modify a page)
- [ ] Write a simple test

## Your First Ticket

**Suggested first task:** Make the MyEnrollments page display actual data

1. Open `Presentation/Pages/MyEnrollments.razor`
2. Add `@inject IUnitOfWork UnitOfWork`
3. Add `OnInitializedAsync()` method
4. Load enrollments: `await UnitOfWork.Enrollments.GetAllActiveAsync()`
5. Display in a Radzen DataGrid
6. Test locally

Estimated time: 30 minutes

## Getting Help

1. Check if another entity does something similar
   - Example: How does Courses page load data? Copy that pattern
2. Review ARCHITECTURE.md section on your specific task
3. Look at existing Blazor pages for patterns
4. Debug with SQL Server Management Studio
5. Check error messages carefully - they usually point to the issue

## Key Files to Know

| File | Purpose | Edit when |
|------|---------|-----------|
| Program.cs | Dependency injection setup | Adding services |
| MainLayout.razor | App layout, navigation | Changing menu items |
| ELearningDbContext.cs | Database config | Adding entities |
| MappingProfile.cs | Entity↔DTO mappings | Adding properties |
| IUnitOfWork.cs | Repository access | Adding new repos |
| UnitOfWork.cs | Repository initialization | Adding repos |

## Remember

> **The beauty of onion architecture:** Each layer has ONE job.
> - Domain: Define data (entities)
> - Application: Define contracts (DTOs, interfaces)
> - Infrastructure: Implement data access (repositories)
> - Presentation: Show and interact (UI)

When you understand which layer handles what, everything becomes clear.

Good luck! 🚀
