# e-Learning Platform

A comprehensive enterprise-level e-learning application built with .NET 10, Blazor Server, and Onion Architecture.

## 🏗️ Architecture Overview

### Onion Architecture Layers

```
┌─────────────────────────────────────────────────────────┐
│                  Presentation Layer                      │
│         (Blazor Server + Radzen Components)             │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│                 Application Layer                        │
│    (DTOs, Interfaces, Services, MappingProfiles)       │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│               Infrastructure Layer                       │
│        (EF Core, Repositories, UnitOfWork)             │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│                   Domain Layer                           │
│        (Entities, Interfaces, Business Rules)          │
└─────────────────────────────────────────────────────────┘
```

## 📁 Project Structure

```
ELearning/
├── ELearning.Domain/                 # Core business entities
│   ├── Common/
│   │   ├── IEntity.cs               # Generic entity interface
│   │   └── BaseEntity.cs            # Base entity implementation
│   └── Entities/
│       ├── User.cs                  # User entity with Google Auth
│       ├── Course.cs                # Course entity
│       ├── Lesson.cs                # Lesson entity
│       ├── Enrollment.cs            # Student enrollment tracking
│       └── LessonProgress.cs        # Lesson completion tracking
│
├── ELearning.Application/            # Application business logic
│   ├── DTOs/
│   │   ├── UserDto.cs
│   │   ├── CourseDto.cs
│   │   ├── LessonDto.cs
│   │   └── EnrollmentDto.cs
│   ├── Interfaces/
│   │   ├── IRepository.cs           # Generic repository interface
│   │   └── IUnitOfWork.cs           # Unit of Work pattern
│   ├── Mappings/
│   │   └── MappingProfile.cs        # AutoMapper configurations
│   └── Services/
│       └── IGenericService.cs       # Generic service interface
│
├── ELearning.Infrastructure/         # Data access & external services
│   ├── Data/
│   │   └── ELearningDbContext.cs    # EF Core DbContext
│   ├── Repositories/
│   │   └── Repository.cs            # Generic repository implementation
│   └── UnitOfWork/
│       └── UnitOfWork.cs            # Unit of Work implementation
│
└── ELearning.Presentation/           # Blazor Server UI
    ├── Pages/
    │   ├── Index.razor              # Dashboard
    │   ├── Courses.razor            # Course listing
    │   ├── MyEnrollments.razor       # Student courses
    │   └── Certificates.razor       # Certificates page
    ├── Layout/
    │   └── MainLayout.razor         # Main layout with navigation
    ├── Components/
    │   └── RedirectToLogin.razor    # Auth redirect
    ├── App.razor                     # Main app component
    ├── Program.cs                    # Dependency injection setup
    └── appsettings.json             # Configuration
```

## 🚀 Key Features

### Generic Abstractions (Onion Architecture Pattern)
- **IEntity<TKey>** - Base interface for all entities
- **IRepository<TEntity, TKey>** - Generic repository pattern
- **IUnitOfWork** - Manages multiple repositories with transactions
- **IGenericService<TEntity, TDto>** - Generic service layer abstraction

### Database Layer (EF Core + SQL Server)
- Soft delete pattern (IsDeleted flag)
- Automatic timestamp tracking (CreatedAt, UpdatedAt)
- Global query filters for soft deletes
- Full fluent API configuration
- Transaction support

### Authentication & Authorization
- Google OAuth 2.0 integration
- Cookie-based authentication
- Role-based access control (Student, Instructor, Admin)
- Automatic user creation on first login

### Frontend (Blazor Server + Radzen)
- Server-side rendering for maximum performance
- Radzen components for professional UI:
  - DataGrid for data display
  - Forms for CRUD operations
  - Dialogs for modals
  - Notifications for user feedback
- Responsive design with Bootstrap

## 🛠️ Technology Stack

- **Framework:** .NET 10
- **UI:** Blazor Server + Radzen Components
- **Database:** EF Core + SQL Server
- **Authentication:** Google OAuth 2.0 + Cookie Authentication
- **Mapping:** AutoMapper
- **Architecture:** Onion Architecture with Generic Abstractions

## 📋 Prerequisites

- .NET 10 SDK
- SQL Server (Express or higher)
- Visual Studio 2022 / VS Code with C# extension
- Google OAuth credentials (see setup instructions)

## 🔧 Setup Instructions

### 1. Clone/Extract the Project
```bash
cd ELearning
```

### 2. Update Google OAuth Credentials
**SECURITY WARNING**: The provided credentials are exposed. You must regenerate them:

1. Go to [Google Cloud Console](https://console.cloud.google.com/)
2. Navigate to Credentials → OAuth 2.0 Client IDs
3. Click on "Blazor server e-learning" or create a new Web Application credential
4. Regenerate the client secret
5. Update `appsettings.json`:

```json
{
  "GoogleOAuth": {
    "ClientId": "YOUR_NEW_CLIENT_ID",
    "ClientSecret": "YOUR_NEW_CLIENT_SECRET",
    "RedirectUri": "https://localhost:7176/signin-google"
  }
}
```

### 3. Configure Database Connection
Edit `ELearning.Presentation/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=ELearningDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

For local SQL Server (Windows Authentication):
```json
"DefaultConnection": "Server=.;Database=ELearningDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

For SQL Server with Authentication:
```json
"DefaultConnection": "Server=YOUR_SERVER;Database=ELearningDb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
```

### 4. Run Migrations
Open Package Manager Console in Visual Studio (set default project to ELearning.Presentation):

```powershell
Update-Database
```

Or using .NET CLI:
```bash
dotnet ef database update --project ELearning.Infrastructure --startup-project ELearning.Presentation
```

### 5. Run the Application
```bash
cd ELearning.Presentation
dotnet run
```

The application will be available at: `https://localhost:7176`

## 🔑 Default Credentials

After running migrations, an instructor account is seeded:
- **Email:** instructor@example.com
- **Password:** Use Google OAuth sign-in

## 📚 Understanding the Codebase

### Quick Onboarding (1-1.5 hours)

#### Phase 1: Domain Layer (15 mins)
1. Open `ELearning.Domain/Common/IEntity.cs` - Understand the base entity interface
2. Open `ELearning.Domain/Entities/User.cs` - See a concrete entity implementation
3. Note how entities use generic interfaces and inheritance

#### Phase 2: Application Layer (20 mins)
1. Open `ELearning.Application/Interfaces/IRepository.cs` - Generic repository abstraction
2. Open `ELearning.Application/DTOs/UserDto.cs` - Data transfer objects
3. Open `ELearning.Application/Mappings/MappingProfile.cs` - AutoMapper configuration

#### Phase 3: Infrastructure Layer (20 mins)
1. Open `ELearning.Infrastructure/Data/ELearningDbContext.cs` - EF Core configuration
2. Open `ELearning.Infrastructure/Repositories/Repository.cs` - Generic repository implementation
3. Open `ELearning.Infrastructure/UnitOfWork/UnitOfWork.cs` - UnitOfWork pattern

#### Phase 4: Presentation Layer (15 mins)
1. Open `ELearning.Presentation/Program.cs` - Dependency injection setup
2. Open `ELearning.Presentation/Pages/Courses.razor` - Radzen DataGrid example
3. Open `ELearning.Presentation/Layout/MainLayout.razor` - Layout and authentication

### Data Flow Example: Listing Courses

```
1. User clicks "Courses" in MainLayout.razor
   ↓
2. Courses.razor page loads
   OnInitializedAsync() → LoadCourses()
   ↓
3. LoadCourses calls:
   UnitOfWork.Courses.GetAllActiveAsync()
   ↓
4. Repository<Course>.GetAllActiveAsync() executes:
   _dbSet.Where(e => !e.IsDeleted).ToListAsync()
   ↓
5. EF Core translates to SQL and queries SQL Server
   ↓
6. Results mapped to CourseDto using AutoMapper
   ↓
7. Radzen DataGrid renders the results
```

## 🔄 Generic Pattern Walkthrough

### Adding a New Entity (Example: Quiz)

1. **Domain Layer:**
   ```csharp
   // ELearning.Domain/Entities/Quiz.cs
   public class Quiz : BaseEntity
   {
       public required string Title { get; set; }
       public int LessonId { get; set; }
       public virtual Lesson? Lesson { get; set; }
   }
   ```

2. **Application Layer:**
   ```csharp
   // ELearning.Application/DTOs/QuizDto.cs
   public class QuizDto
   {
       public int Id { get; set; }
       public string Title { get; set; }
       public int LessonId { get; set; }
   }
   
   // ELearning.Application/Mappings/MappingProfile.cs
   CreateMap<Quiz, QuizDto>().ReverseMap();
   ```

3. **Infrastructure Layer:**
   ```csharp
   // ELearning.Infrastructure/Data/ELearningDbContext.cs
   public DbSet<Quiz> Quizzes { get; set; }
   
   // In OnModelCreating:
   modelBuilder.Entity<Quiz>(entity => {
       entity.HasKey(e => e.Id);
       entity.Property(e => e.Title).IsRequired();
       entity.HasOne(e => e.Lesson)
           .WithMany()
           .HasForeignKey(e => e.LessonId)
           .OnDelete(DeleteBehavior.Cascade);
   });
   
   // IUnitOfWork.cs - Add property
   IRepository<Quiz> Quizzes { get; }
   
   // UnitOfWork.cs - Add lazy initialization
   private IRepository<Quiz>? _quizzes;
   public IRepository<Quiz> Quizzes => _quizzes ??= new Repository<Quiz>(_context);
   ```

4. **Presentation Layer:**
   ```csharp
   // ELearning.Presentation/Pages/Quizzes.razor
   @inject IUnitOfWork UnitOfWork
   
   var quizzes = await UnitOfWork.Quizzes.GetAllAsync();
   ```

## 🧪 Testing the API

### Getting Current User (Google OAuth)
After logging in, the user's claims are available in the AuthenticationState:

```csharp
@code {
    private async Task GetCurrentUser()
    {
        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;
        var email = user.FindFirst(ClaimTypes.Email)?.Value;
        var name = user.FindFirst(ClaimTypes.Name)?.Value;
    }
}
```

### Database Queries
You can inspect database operations in SQL Server:
1. Open SQL Server Management Studio
2. Connect to your local SQL Server
3. View `ELearningDb` database
4. Tables show soft-deleted records with `IsDeleted = 1`

## 📝 Common Tasks

### Creating a Course
```csharp
var course = new Course
{
    Title = "C# Basics",
    Description = "Learn C# from scratch",
    InstructorId = instructorId,
    Status = CourseStatus.Draft
};

await UnitOfWork.Courses.AddAsync(course);
await UnitOfWork.SaveChangesAsync();
```

### Enrolling a Student
```csharp
var enrollment = new Enrollment
{
    StudentId = studentId,
    CourseId = courseId,
    Status = EnrollmentStatus.Active
};

await UnitOfWork.Enrollments.AddAsync(enrollment);
await UnitOfWork.SaveChangesAsync();
```

### Tracking Lesson Progress
```csharp
var progress = new LessonProgress
{
    EnrollmentId = enrollmentId,
    LessonId = lessonId,
    IsCompleted = true,
    CompletedAt = DateTime.UtcNow
};

await UnitOfWork.LessonProgresses.AddAsync(progress);
await UnitOfWork.SaveChangesAsync();
```

## 🐛 Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure database user has proper permissions

### Google OAuth Issues
- Verify ClientId and ClientSecret in appsettings.json
- Check redirect URIs in Google Cloud Console match your application
- Clear browser cookies and cache

### Entity Framework Issues
- Run `dotnet ef database drop` to reset
- Run `dotnet ef database update` to re-apply migrations

## 🚀 Deployment

### Production Checklist
- [ ] Update Google OAuth credentials for production domain
- [ ] Use SQL Server connection with strong password
- [ ] Enable HTTPS with valid certificate
- [ ] Configure CORS properly
- [ ] Set up automated backups
- [ ] Enable SQL Server encryption
- [ ] Use environment variables for sensitive data

## 📖 Additional Resources

- [Onion Architecture](https://jeffreypalermo.com/2008/07/the-onion-architecture- јануар-2008/)
- [Blazor Server Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [EF Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [Radzen Blazor Components](https://www.radzen.com/docs/guide/first-use/)

## 📄 License

This project is provided as-is for educational and commercial use.

## ⚠️ Security Notes

1. **Never commit credentials to version control**
2. **Regenerate Google OAuth secrets immediately** (provided ones are exposed)
3. **Use environment variables for sensitive configuration in production**
4. **Enable HTTPS everywhere**
5. **Implement rate limiting**
6. **Validate all user inputs**
7. **Use parameterized queries** (EF Core handles this)

## 📞 Support

For issues and questions:
1. Check the troubleshooting section
2. Review the architecture walkthrough
3. Examine similar implementations in the codebase
