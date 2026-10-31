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


