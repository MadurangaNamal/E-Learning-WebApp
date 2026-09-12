# Onion Architecture Deep Dive

This document explains the onion architecture implementation in this e-learning platform and how to leverage it for maximum maintainability and scalability.

## Architecture Layers Explained

### 1. Domain Layer (Core)
The innermost layer containing pure business logic with **zero dependencies on external libraries** (except standard .NET types).

**Key Characteristics:**
- No references to other projects
- Contains only business entities and interfaces
- No database-specific code
- No framework-specific code
- Contains business rules and validation logic

**Files:**
```
ELearning.Domain/
├── Common/
│   ├── IEntity<TKey>          # Generic entity interface
│   └── BaseEntity<TKey>        # Base implementation
└── Entities/
    ├── User.cs                 # Pure business entity
    ├── Course.cs
    ├── Lesson.cs
    ├── Enrollment.cs
    └── LessonProgress.cs
```

**Example: User Entity**
```csharp
public class User : BaseEntity
{
    public required string Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    // ... other properties
    
    // NO navigation to repositories
    // NO database configuration
    // NO service calls
}
```

**Why This Matters:**
- If you switch from SQL Server to PostgreSQL, no Domain changes needed
- If you replace Entity Framework with Dapper, no Domain changes needed
- Domain logic is testable without any database or UI setup

---

### 2. Application Layer
The middle layer containing DTOs, service interfaces, and business logic rules.

**Key Characteristics:**
- Depends only on Domain layer
- Contains application-level abstractions (IRepository, IUnitOfWork)
- Houses DTOs (Data Transfer Objects)
- Contains AutoMapper configurations
- Orchestrates domain entities for business operations

**Files:**
```
ELearning.Application/
├── DTOs/                       # Data transfer objects (no logic)
│   ├── UserDto.cs
│   ├── CourseDto.cs
│   └── ...
├── Interfaces/
│   ├── IRepository<T>          # Generic repository abstraction
│   └── IUnitOfWork             # Transaction management
├── Mappings/
│   └── MappingProfile.cs       # AutoMapper entity↔DTO mappings
└── Services/
    └── IGenericService<T>      # Generic service interface
```

**Example: IRepository Pattern**
```csharp
public interface IRepository<TEntity, TKey> where TEntity : IEntity<TKey>
{
    Task<TEntity?> GetByIdAsync(TKey id);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity> AddAsync(TEntity entity);
    Task<TEntity> UpdateAsync(TEntity entity);
    Task DeleteAsync(TKey id);
}
```

**Why This Matters:**
- Business logic (repositories, services) is abstracted
- Implementation can be swapped without changing application logic
- Easy to mock for unit testing

---

### 3. Infrastructure Layer
The middle-outer layer implementing concrete data access and external service integrations.

**Key Characteristics:**
- Depends on Application and Domain layers
- Implements IRepository with EF Core
- Implements IUnitOfWork for transaction management
- Contains DbContext and data configurations
- Handles database migrations

**Files:**
```
ELearning.Infrastructure/
├── Data/
│   └── ELearningDbContext.cs   # EF Core DbContext with Fluent API
├── Repositories/
│   └── Repository<T>.cs        # Generic repository implementation
└── UnitOfWork/
    └── UnitOfWork.cs           # Transaction management
```

**Example: Repository Implementation**
```csharp
public class Repository<TEntity, TKey> : IRepository<TEntity, TKey>
    where TEntity : class, IEntity<TKey>
{
    protected readonly ELearningDbContext _context;
    
    public async Task<TEntity?> GetByIdAsync(TKey id)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Id.Equals(id));
    }
}
```

**Why This Matters:**
- Database implementation details are hidden
- Easy to switch database providers (SQL Server → PostgreSQL)
- Transaction management centralized in UnitOfWork
- Query optimization centralized

---

### 4. Presentation Layer (Outermost)
The outermost layer containing the Blazor Server UI.

**Key Characteristics:**
- Depends on Application layer
- Contains UI components (Blazor pages)
- Handles user interaction and routing
- Uses services from Application layer
- Contains no business logic

**Files:**
```
ELearning.Presentation/
├── Pages/
│   ├── Index.razor             # Dashboard
│   ├── Courses.razor           # List courses
│   └── ...
├── Layout/
│   ├── MainLayout.razor        # Master layout
│   └── _Imports.razor          # Global namespaces
├── Components/
│   └── RedirectToLogin.razor   # Reusable components
├── App.razor                    # Main app
├── Program.cs                   # Dependency injection
└── appsettings.json            # Configuration
```

**Example: Courses Page (No Business Logic)**
```csharp
@page "/courses"
@inject IUnitOfWork UnitOfWork
@inject NotificationService NotificationService

private async Task LoadCourses()
{
    // Call application layer
    var courses = await UnitOfWork.Courses.GetAllAsync();
    
    // Convert to DTO
    // Pass to UI
}
```

**Why This Matters:**
- UI is thin and focused on presentation
- Business logic is reusable for APIs, console apps, etc.
- Easy to unit test without UI

---

## Dependency Flow

```
     Presentation Layer
            ↓ (depends on)
     Application Layer
            ↓ (depends on)
     Infrastructure Layer
            ↓ (depends on)
     Domain Layer
```

**Important:** Each layer can only depend on layers **below** it, never above.

## Generic Abstraction Pattern

The codebase uses generic abstractions at every level to maximize reusability:

### Level 1: Entity Interface
```csharp
public interface IEntity<TKey> where TKey : struct
{
    TKey Id { get; set; }
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
    bool IsDeleted { get; set; }
}
```

### Level 2: Repository Interface
```csharp
public interface IRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>
{
    Task<TEntity?> GetByIdAsync(TKey id);
    Task<IEnumerable<TEntity>> GetAllAsync();
    // ... other CRUD methods
}
```

### Level 3: Repository Implementation
```csharp
public class Repository<TEntity, TKey> : IRepository<TEntity, TKey>
{
    // Concrete implementation for ALL entities
}
```

### Level 4: Unit of Work
```csharp
public interface IUnitOfWork
{
    IRepository<User> Users { get; }
    IRepository<Course> Courses { get; }
    IRepository<Lesson> Lessons { get; }
    // ... other repositories
    
    Task<int> SaveChangesAsync();
}
```

**Benefit:** Add a new entity and you get repository functionality automatically!

---

## Data Flow: Complete Example

Tracing a request from UI to Database:

### Scenario: Load courses for display

```
1. USER CLICKS "COURSES" LINK
   └─ Browser navigates to /courses

2. BLAZOR LOADS COURSES.RAZOR PAGE
   └─ Courses.razor loads
   └─ OnInitializedAsync() runs

3. PAGE CALLS APPLICATION LAYER
   ┌─ Courses.razor
   ├─ @inject IUnitOfWork UnitOfWork
   ├─ var courses = await UnitOfWork.Courses.GetAllAsync()
   └─ (calls Application/Interfaces/IUnitOfWork.cs)

4. UNITOFWORK DELEGATES TO REPOSITORY
   ┌─ UnitOfWork.cs
   ├─ public IRepository<Course> Courses
   │  => new Repository<Course>(_context)
   └─ (calls Repository<Course>.GetAllAsync())

5. REPOSITORY EXECUTES DATABASE QUERY
   ┌─ Repository<Course, int>.cs
   ├─ var result = await _dbSet.Where(e => !e.IsDeleted).ToListAsync()
   └─ (calls ELearningDbContext)

6. EF CORE TRANSLATES TO SQL
   ┌─ ELearningDbContext.cs
   ├─ SELECT * FROM Courses WHERE IsDeleted = 0
   └─ (sends to SQL Server)

7. SQL SERVER EXECUTES QUERY
   └─ Returns result set

8. EF CORE MATERIALIZES ENTITIES
   ┌─ Converts DataReader rows to Course objects
   └─ Returns List<Course>

9. AUTOMAPPER CONVERTS TO DTO
   ┌─ AutoMapper intercepts (in real implementation)
   ├─ Course entity → CourseDto
   └─ Returns List<CourseDto>

10. PRESENTATION LAYER RENDERS
    ┌─ Courses.razor receives DTOs
    ├─ Binds to Radzen DataGrid
    └─ Component renders HTML

11. BROWSER DISPLAYS
    └─ User sees course list
```

## Best Practices

### 1. Keep Domain Layer Pure
❌ DON'T:
```csharp
// Domain/Entities/Course.cs
public class Course : BaseEntity
{
    public async Task Save()  // ❌ Wrong!
    {
        // Database call in domain
    }
}
```

✅ DO:
```csharp
// Domain/Entities/Course.cs
public class Course : BaseEntity
{
    public required string Title { get; set; }
    // ✓ Pure data & properties only
}

// Application/Services/CourseService.cs
public class CourseService
{
    private readonly IRepository<Course> _courseRepository;
    
    public async Task SaveCourse(Course course)
    {
        await _courseRepository.UpdateAsync(course);
    }
}
```

### 2. Use DTOs in Presentation
❌ DON'T:
```csharp
// Blazor component
public List<Course> Courses { get; set; }  // ❌ Exposing entity

@foreach (var course in Courses)
{
    <p>@course.InternalNotes</p>  // ❌ Leaking internal data
}
```

✅ DO:
```csharp
// Blazor component
public List<CourseDto> Courses { get; set; }  // ✓ Using DTO

@foreach (var course in Courses)
{
    <p>@course.Title</p>  // ✓ Only public data
}
```

### 3. Keep Infrastructure Details Hidden
❌ DON'T:
```csharp
// Blazor component
@inject DbContext context

private async Task LoadCourses()
{
    var courses = await context.Courses.ToListAsync();  // ❌ Direct DB access
}
```

✅ DO:
```csharp
// Blazor component
@inject IUnitOfWork unitOfWork

private async Task LoadCourses()
{
    var courses = await unitOfWork.Courses.GetAllAsync();  // ✓ Abstracted
}
```

### 4. Business Logic in Application Layer
❌ DON'T:
```csharp
// Blazor component
private async Task EnrollStudent(int studentId, int courseId)
{
    var enrollment = new Enrollment { ... };
    await unitOfWork.Enrollments.AddAsync(enrollment);
    
    // Business logic in UI
    var student = await unitOfWork.Users.GetByIdAsync(studentId);
    student.UpdatedAt = DateTime.UtcNow;
    await unitOfWork.Users.UpdateAsync(student);
}
```

✅ DO:
```csharp
// Create EnrollmentService in Application layer
public class EnrollmentService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public async Task EnrollStudentAsync(int studentId, int courseId)
    {
        var enrollment = new Enrollment { ... };
        await _unitOfWork.Enrollments.AddAsync(enrollment);
        
        var student = await _unitOfWork.Users.GetByIdAsync(studentId);
        student.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Users.UpdateAsync(student);
        
        await _unitOfWork.SaveChangesAsync();
    }
}

// Blazor component uses the service
@inject EnrollmentService enrollmentService

private async Task EnrollStudent(int studentId, int courseId)
{
    await enrollmentService.EnrollStudentAsync(studentId, courseId);
}
```

---

## Adding New Features

### Step 1: Define Entity in Domain
```csharp
// Domain/Entities/Quiz.cs
public class Quiz : BaseEntity
{
    public required string Title { get; set; }
    public int LessonId { get; set; }
    public virtual Lesson? Lesson { get; set; }
}
```

### Step 2: Create DTOs in Application
```csharp
// Application/DTOs/QuizDto.cs
public class QuizDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int LessonId { get; set; }
}

// Application/Mappings/MappingProfile.cs
CreateMap<Quiz, QuizDto>().ReverseMap();
```

### Step 3: Configure Database in Infrastructure
```csharp
// Infrastructure/Data/ELearningDbContext.cs
public DbSet<Quiz> Quizzes { get; set; }

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Quiz>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.Lesson)
            .WithMany()
            .HasForeignKey(e => e.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    });
}
```

### Step 4: Add to Unit of Work
```csharp
// Application/Interfaces/IUnitOfWork.cs
public interface IUnitOfWork
{
    IRepository<Quiz> Quizzes { get; }  // ← Add this
    // ...
}

// Infrastructure/UnitOfWork/UnitOfWork.cs
private IRepository<Quiz>? _quizzes;
public IRepository<Quiz> Quizzes 
    => _quizzes ??= new Repository<Quiz>(_context);
```

### Step 5: Create Service (Optional)
```csharp
// Application/Services/QuizService.cs
public class QuizService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public async Task<QuizDto?> GetQuizAsync(int quizId)
    {
        var quiz = await _unitOfWork.Quizzes.GetByIdAsync(quizId);
        // Map to DTO
        return mapper.Map<QuizDto>(quiz);
    }
}
```

### Step 6: Create Migration
```bash
dotnet ef migrations add AddQuiz --project ELearning.Infrastructure --startup-project ELearning.Presentation
dotnet ef database update
```

### Step 7: Use in Presentation
```csharp
// Presentation/Pages/Quizzes.razor
@inject IUnitOfWork unitOfWork

private async Task LoadQuizzes()
{
    var quizzes = await unitOfWork.Quizzes.GetAllAsync();
}
```

**That's it!** The entire abstraction chain works automatically.

---

## Testing Strategy

With this architecture, testing becomes elegant:

### Unit Test Example
```csharp
[TestClass]
public class EnrollmentServiceTests
{
    private Mock<IUnitOfWork> _mockUnitOfWork;
    private EnrollmentService _service;
    
    [TestInitialize]
    public void Setup()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _service = new EnrollmentService(_mockUnitOfWork.Object);
    }
    
    [TestMethod]
    public async Task EnrollStudent_ShouldCreateEnrollment()
    {
        // Arrange
        var studentId = 1;
        var courseId = 1;
        
        // Act
        await _service.EnrollStudentAsync(studentId, courseId);
        
        // Assert
        _mockUnitOfWork.Verify(
            x => x.Enrollments.AddAsync(It.IsAny<Enrollment>()),
            Times.Once
        );
    }
}
```

**Key Benefits:**
- No real database needed for tests
- Mock IUnitOfWork/IRepository
- Tests run in milliseconds
- 100% isolation

---

## Migration Strategy

The architecture makes migrations easy:

### Scenario: Migrate to PostgreSQL
```csharp
// In Program.cs, just change this line:
// FROM:
builder.Services.AddDbContext<ELearningDbContext>(options =>
    options.UseSqlServer(connectionString));

// TO:
builder.Services.AddDbContext<ELearningDbContext>(options =>
    options.UseNpgsql(connectionString));

// Everything else stays the same! ✓
```

No changes needed in:
- Domain layer
- Application layer
- Repository implementations
- Services
- UI

---

## Performance Optimizations

The architecture supports multiple optimization strategies:

### 1. Custom Repository Methods
```csharp
public interface ICourseRepository : IRepository<Course>
{
    Task<IEnumerable<Course>> GetPublishedCoursesAsync();
    Task<IEnumerable<Course>> GetByInstructorAsync(int instructorId);
}

public class CourseRepository : Repository<Course>, ICourseRepository
{
    public async Task<IEnumerable<Course>> GetPublishedCoursesAsync()
    {
        return await GetQueryable()
            .Where(c => c.Status == CourseStatus.Published)
            .Include(c => c.Lessons)
            .ToListAsync();
    }
}
```

### 2. Lazy Loading Control
```csharp
// In Repository
public async Task<Course?> GetCourseWithLessonsAsync(int courseId)
{
    return await _dbSet
        .Include(c => c.Lessons)
        .FirstOrDefaultAsync(c => c.Id == courseId);
}
```

### 3. Caching Layer
```csharp
public class CachedCourseRepository : ICourseRepository
{
    private readonly ICourseRepository _innerRepository;
    private readonly IMemoryCache _cache;
    
    public async Task<Course?> GetByIdAsync(int id)
    {
        var cacheKey = $"course_{id}";
        if (_cache.TryGetValue(cacheKey, out Course course))
            return course;
            
        course = await _innerRepository.GetByIdAsync(id);
        _cache.Set(cacheKey, course, TimeSpan.FromMinutes(10));
        return course;
    }
}
```

---

## Summary

The Onion Architecture in this e-learning platform provides:

✅ **Maintainability** - Each layer has a clear responsibility
✅ **Testability** - Easy to mock and unit test
✅ **Flexibility** - Easy to swap implementations
✅ **Scalability** - Generic patterns work for any entity
✅ **Reusability** - Services can be used by UI, API, CLI, etc.
✅ **Clean Code** - Business logic separated from infrastructure

This architecture is production-ready and follows industry best practices used in enterprise applications worldwide.
