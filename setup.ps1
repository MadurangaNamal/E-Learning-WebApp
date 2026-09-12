#!/usr/bin/env pwsh

# e-Learning Platform Setup Script
# This script automates the setup process

Write-Host "================================" -ForegroundColor Cyan
Write-Host "e-Learning Platform - Setup" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan
Write-Host ""

# Check .NET 10 installation
Write-Host "Checking .NET 10 installation..." -ForegroundColor Yellow
$dotnetVersion = dotnet --version
Write-Host "✓ .NET Version: $dotnetVersion" -ForegroundColor Green

# Check SQL Server connectivity
Write-Host "Checking SQL Server connection..." -ForegroundColor Yellow
try {
    $serverAvailable = sqlcmd -S . -Q "SELECT 1" -b -h -1 2>&1
    if ($?) {
        Write-Host "✓ SQL Server is running" -ForegroundColor Green
    } else {
        Write-Host "✗ SQL Server connection failed" -ForegroundColor Red
        Write-Host "  Please ensure SQL Server is running" -ForegroundColor Yellow
        exit 1
    }
}
catch {
    Write-Host "⚠ SQL Server connection check skipped (sqlcmd not found)" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "⚠️  IMPORTANT: Security Alert" -ForegroundColor Red
Write-Host "The Google OAuth credentials in appsettings.json are EXPOSED." -ForegroundColor Red
Write-Host "You MUST regenerate them at: https://console.cloud.google.com/" -ForegroundColor Red
Write-Host "See SETUP.md for detailed instructions." -ForegroundColor Red
Write-Host ""

# Ask for credential update
$updateCreds = Read-Host "Have you already updated Google OAuth credentials? (yes/no)"
if ($updateCreds -ne "yes" -and $updateCreds -ne "y") {
    Write-Host "Please update credentials in appsettings.json and run this script again." -ForegroundColor Yellow
    exit 1
}

# Restore dependencies
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ NuGet restore failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Packages restored" -ForegroundColor Green

Write-Host ""

# Build solution
Write-Host "Building solution..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Build failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Solution built successfully" -ForegroundColor Green

Write-Host ""

# Apply migrations
Write-Host "Applying database migrations..." -ForegroundColor Yellow
$migrationResult = dotnet ef database update --project ELearning.Infrastructure --startup-project ELearning.Presentation 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Migration failed" -ForegroundColor Red
    Write-Host $migrationResult
    exit 1
}
Write-Host "✓ Database migrations applied" -ForegroundColor Green

Write-Host ""
Write-Host "================================" -ForegroundColor Cyan
Write-Host "Setup Complete! ✓" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Green
Write-Host "1. Open ELearning.sln in Visual Studio" -ForegroundColor White
Write-Host "2. Set ELearning.Presentation as startup project" -ForegroundColor White
Write-Host "3. Press F5 or click Run" -ForegroundColor White
Write-Host "4. Application will open at https://localhost:7176" -ForegroundColor White
Write-Host ""
Write-Host "Or run from command line:" -ForegroundColor Green
Write-Host "  cd ELearning.Presentation" -ForegroundColor White
Write-Host "  dotnet run" -ForegroundColor White
Write-Host ""
Write-Host "For more information, see README.md and SETUP.md" -ForegroundColor Yellow
