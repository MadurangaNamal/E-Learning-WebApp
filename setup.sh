#!/bin/bash

# e-Learning Platform Setup Script for Linux/Mac
# This script automates the setup process

echo "================================"
echo "e-Learning Platform - Setup"
echo "================================"
echo ""

# Check .NET 10 installation
echo "Checking .NET 10 installation..."
dotnetVersion=$(dotnet --version)
echo "✓ .NET Version: $dotnetVersion"

echo ""
echo "⚠️  IMPORTANT: Security Alert"
echo "The Google OAuth credentials in appsettings.json are EXPOSED."
echo "You MUST regenerate them at: https://console.cloud.google.com/"
echo "See SETUP.md for detailed instructions."
echo ""

# Ask for credential update
read -p "Have you already updated Google OAuth credentials? (yes/no): " updateCreds
if [[ "$updateCreds" != "yes" && "$updateCreds" != "y" ]]; then
    echo "Please update credentials in appsettings.json and run this script again."
    exit 1
fi

# Restore dependencies
echo "Restoring NuGet packages..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "✗ NuGet restore failed"
    exit 1
fi
echo "✓ Packages restored"

echo ""

# Build solution
echo "Building solution..."
dotnet build
if [ $? -ne 0 ]; then
    echo "✗ Build failed"
    exit 1
fi
echo "✓ Solution built successfully"

echo ""

# Apply migrations
echo "Applying database migrations..."
dotnet ef database update --project ELearning.Infrastructure --startup-project ELearning.Presentation
if [ $? -ne 0 ]; then
    echo "✗ Migration failed"
    exit 1
fi
echo "✓ Database migrations applied"

echo ""
echo "================================"
echo "Setup Complete! ✓"
echo "================================"
echo ""
echo "Next steps:"
echo "1. Open ELearning.sln in Visual Studio or VS Code"
echo "2. Set ELearning.Presentation as startup project"
echo "3. Run: dotnet run"
echo "4. Application will open at https://localhost:7176"
echo ""
echo "Or run directly:"
echo "  cd ELearning.Presentation"
echo "  dotnet run"
echo ""
echo "For more information, see README.md and SETUP.md"
