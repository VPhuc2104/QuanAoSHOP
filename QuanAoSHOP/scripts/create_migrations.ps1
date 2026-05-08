# Create EF Migrations (Code First) and update database
# Run from Package Manager Console or PowerShell with NuGet packages restored

Write-Host "Enable-Migrations and Add-Migration steps may require enabling EF migrations in the project."
Write-Host "If using Package Manager Console inside Visual Studio, run:"
Write-Host "PM> Enable-Migrations"
Write-Host "PM> Add-Migration InitialCreate"
Write-Host "PM> Update-Database"

# This script only prints guidance; migrations need to run in Package Manager Console.
