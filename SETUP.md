# Quick Setup Guide

## Prerequisites
- .NET 10 SDK installed
- SQL Server (Express or higher) installed and running
- Visual Studio 2022 OR VS Code

## Step 1: Update Google OAuth Credentials ⚠️ CRITICAL

The provided Google OAuth credentials are **EXPOSED**. You MUST regenerate them:

1. Visit: https://console.cloud.google.com/
2. Select the "e-learning-app-508407" project
3. Go to: Credentials → OAuth 2.0 Client IDs → "Blazor server e-learning"
4. Click: "Regenerate secret"
5. Update `ELearning.Presentation/appsettings.json`:

```json
{
  "GoogleOAuth": {
    "ClientId": "YOUR_NEW_CLIENT_ID",
    "ClientSecret": "YOUR_NEW_CLIENT_SECRET"
  }
}
```

## Step 2: Configure Database Connection

Edit `ELearning.Presentation/appsettings.json` and update the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ELearningDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Options:**
- **Local (Windows Auth):** `Server=.;Database=ELearningDb;Trusted_Connection=True;TrustServerCertificate=True;`
- **Local IP:** `Server=127.0.0.1;Database=ELearningDb;Trusted_Connection=True;TrustServerCertificate=True;`
- **With Username:** `Server=YOUR_SERVER;Database=ELearningDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True;`

## Step 3: Open the Solution

**Visual Studio:**
```bash
# In Visual Studio, open ELearning.sln
# The solution will load all 4 projects automatically
```

**VS Code:**
```bash
cd ELearning.Presentation
code .
```

## Step 4: Apply Database Migrations

### Option A: Visual Studio Package Manager Console
```powershell
# Set Default project to: ELearning.Presentation
# In Package Manager Console:
Update-Database
```

### Option B: .NET CLI
```bash
dotnet ef database update --project ELearning.Infrastructure --startup-project ELearning.Presentation
```

## Step 5: Run the Application

### Visual Studio
1. Set `ELearning.Presentation` as startup project
2. Press `F5` or click Run
3. Application opens at: https://localhost:7176

### .NET CLI
```bash
cd ELearning.Presentation
dotnet run
```

## Step 6: Login

1. Click "Sign in with Google"
2. Log in with your Google account
3. First login automatically creates a user account
4. You're redirected to dashboard

## Verification Checklist

- [ ] All 4 projects load without errors
- [ ] Database connection successful (no connection errors)
- [ ] Migrations applied successfully
- [ ] Application runs on https://localhost:7176
- [ ] "Sign in with Google" button works
- [ ] Can login with Google account
- [ ] Dashboard displays after login

## Troubleshooting

### "Cannot connect to database"
- Ensure SQL Server is running: `sqlcmd -S . -Q "SELECT @@VERSION"`
- Check connection string in appsettings.json
- Verify database user has permissions

### "Google OAuth redirect error"
- Verify ClientId and ClientSecret in appsettings.json
- Check Google Cloud Console → Credentials → OAuth Client IDs
- Ensure redirect URIs include: `https://localhost:7176/signin-google`

### "Migrations failed"
```bash
# Reset database
dotnet ef database drop --force --project ELearning.Infrastructure --startup-project ELearning.Presentation

# Reapply migrations
dotnet ef database update --project ELearning.Infrastructure --startup-project ELearning.Presentation
```

### "Port 7176 already in use"
Edit `ELearning.Presentation/Properties/launchSettings.json`:
```json
{
  "profiles": {
    "https": {
      "applicationUrl": "https://localhost:7177;http://localhost:5207"
    }
  }
}
```

## Next Steps

After successful setup, see `README.md` for:
- Architecture overview
- Project structure explanation
- How to understand the codebase (1-1.5 hours)
- Adding new features
- Testing and deployment

## Project Structure Reminder

```
ELearning/
├── ELearning.Domain/           ← Entities & interfaces
├── ELearning.Application/      ← DTOs, Services, Mappings
├── ELearning.Infrastructure/   ← EF Core, Repositories, Database
└── ELearning.Presentation/     ← Blazor Server UI
```

Each layer depends only on layers below it (clean architecture).

## Common Questions

**Q: Do I need to create the database manually?**
A: No. Running migrations auto-creates the database.

**Q: Can I use a different database?**
A: The current setup uses SQL Server. To change, modify DbContext in Infrastructure layer.

**Q: How do I add a new feature?**
A: See README.md section "Adding a New Entity"

**Q: Is this production-ready?**
A: The structure is enterprise-grade. Before deploying:
- Regenerate Google OAuth credentials
- Set up proper SSL certificates
- Use environment variables for secrets
- Enable database backups
- Add logging and monitoring

Good luck! 🚀
