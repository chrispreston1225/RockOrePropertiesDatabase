# Fix DevExpress version conflict by removing v25.2 references
# and keeping only v26.1 references

$projectFile = "RockOrePropertiesDatabase.csproj"

Write-Host "Reading project file..." -ForegroundColor Cyan
$content = Get-Content $projectFile -Raw

Write-Host "Removing v25.2 references..." -ForegroundColor Yellow

# Remove all v25.2 references
$content = $content -replace '\s*<Reference Include="DevExpress\.Data\.Desktop\.v25\.2.*?/>\s*', ''
$content = $content -replace '\s*<Reference Include="DevExpress\.Data\.v25\.2.*?/>\s*', ''
$content = $content -replace '\s*<Reference Include="DevExpress\.Drawing\.v25\.2.*?/>\s*', ''
$content = $content -replace '\s*<Reference Include="DevExpress\.Printing\.v25\.2\.Core.*?/>\s*', ''
$content = $content -replace '\s*<Reference Include="DevExpress\.Sparkline\.v25\.2\.Core.*?/>\s*', ''
$content = $content -replace '\s*<Reference Include="DevExpress\.Utils\.v25\.2.*?/>\s*', ''
$content = $content -replace '\s*<Reference Include="DevExpress\.XtraEditors\.v25\.2.*?/>\s*', ''

Write-Host "Saving updated project file..." -ForegroundColor Cyan
$content | Set-Content $projectFile -NoNewline

Write-Host ""
Write-Host "SUCCESS: DevExpress v25.2 references removed!" -ForegroundColor Green
Write-Host "Only v26.1 references remain." -ForegroundColor Green
Write-Host ""
Write-Host "Please:" -ForegroundColor Yellow
Write-Host "1. Close and reopen Visual Studio" -ForegroundColor Yellow
Write-Host "2. Rebuild the solution" -ForegroundColor Yellow
