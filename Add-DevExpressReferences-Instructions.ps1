# Add DevExpress References to Project
# This script adds the necessary DevExpress NuGet packages

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Adding DevExpress References" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$packageVersion = "25.2.6"
$userProfile = $env:USERPROFILE

# DevExpress packages to install
$packages = @(
	"DevExpress.Data",
	"DevExpress.Utils",
	"DevExpress.Win.Editors"
)

Write-Host "DevExpress Version: $packageVersion" -ForegroundColor Yellow
Write-Host ""

# Check if packages are already downloaded
Write-Host "Checking DevExpress packages in NuGet cache..." -ForegroundColor Yellow

foreach ($package in $packages) {
	$packagePath = "$userProfile\.nuget\packages\$($package.ToLower())\$packageVersion"
	if (Test-Path $packagePath) {
		Write-Host "✓ Found: $package" -ForegroundColor Green
	} else {
		Write-Host "✗ Missing: $package" -ForegroundColor Red
	}
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Manual Steps Required" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Since the solution is open in Visual Studio, please follow these steps:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. In Visual Studio, right-click on the project 'RockOrePropertiesDatabase'" -ForegroundColor White
Write-Host "2. Select 'Manage NuGet Packages...'" -ForegroundColor White
Write-Host "3. Click on the 'Browse' tab" -ForegroundColor White
Write-Host "4. Search for and install these packages (version $packageVersion):" -ForegroundColor White
Write-Host "   - DevExpress.Win.Editors" -ForegroundColor Cyan
Write-Host ""
Write-Host "OR" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. Close Visual Studio completely" -ForegroundColor White
Write-Host "2. Run this script: .\Add-DevExpressReferences-Manual.ps1" -ForegroundColor White
Write-Host "3. Reopen Visual Studio" -ForegroundColor White
Write-Host ""

# Create a backup instruction
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Quick Reference - Package Manager Console" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Open Package Manager Console in Visual Studio (Tools > NuGet Package Manager > Package Manager Console)" -ForegroundColor Yellow
Write-Host "Then run:" -ForegroundColor Yellow
Write-Host ""
Write-Host "Install-Package DevExpress.Win.Editors -Version 25.2.6" -ForegroundColor Cyan
Write-Host ""
