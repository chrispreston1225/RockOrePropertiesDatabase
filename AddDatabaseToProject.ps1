# Script to add database files to project file
# Run this with Visual Studio CLOSED

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Add Database Files to Project" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if Visual Studio is running
$vsProcesses = Get-Process | Where-Object { $_.ProcessName -like "devenv" }
if ($vsProcesses) {
    Write-Host "WARNING: Visual Studio is running!" -ForegroundColor Red
    Write-Host "Please close Visual Studio before running this script." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Running Visual Studio processes:" -ForegroundColor Yellow
    $vsProcesses | ForEach-Object { Write-Host "  - $($_.ProcessName) (PID: $($_.Id))" -ForegroundColor White }
    Write-Host ""
    $response = Read-Host "Do you want to continue anyway? (yes/no)"
    if ($response -ne "yes") {
        Write-Host "Aborted." -ForegroundColor Yellow
        exit 0
    }
}

$projectFile = "RockOrePropertiesDatabase.csproj"

if (-not (Test-Path $projectFile)) {
    Write-Host "ERROR: Project file not found: $projectFile" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "Reading project file..." -ForegroundColor Yellow
$content = Get-Content $projectFile -Raw

# Check if database files are already included
if ($content -match "RockData\.db" -and $content -match "RockData_Template\.db") {
    Write-Host ""
    Write-Host "Database files are already included in the project!" -ForegroundColor Green
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit 0
}

Write-Host "Adding database files to project..." -ForegroundColor Yellow

# Find the last </ItemGroup> before the Import statement
$importPattern = '<Import Project="\$\(MSBuildToolsPath\)\\Microsoft\.CSharp\.targets" />'
$itemGroupToAdd = @"
  <ItemGroup>
    <None Include="RockData.db">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
    <None Include="RockData_Template.db">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
  </ItemGroup>
"@

# Replace the Import line with ItemGroup + Import
$newContent = $content -replace $importPattern, ($itemGroupToAdd + "`r`n  " + '<Import Project="$(MSBuildToolsPath)\Microsoft.CSharp.targets" />')

# Backup original file
$backupFile = "$projectFile.backup"
Copy-Item $projectFile -Destination $backupFile -Force
Write-Host "Backup created: $backupFile" -ForegroundColor Gray

# Write new content
$newContent | Set-Content $projectFile -Encoding UTF8

Write-Host ""
Write-Host "Project file updated successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "Changes made:" -ForegroundColor Cyan
Write-Host "  - Added RockData.db with CopyToOutputDirectory=PreserveNewest" -ForegroundColor White
Write-Host "  - Added RockData_Template.db with CopyToOutputDirectory=PreserveNewest" -ForegroundColor White
Write-Host ""
Write-Host "Both database files will now be automatically copied to the output directory on every build." -ForegroundColor Green
Write-Host ""
Write-Host "Backup saved to: $backupFile" -ForegroundColor Gray
Write-Host ""

Read-Host "Press Enter to exit"
