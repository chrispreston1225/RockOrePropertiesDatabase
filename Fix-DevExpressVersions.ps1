# Fix DevExpress Version Conflict
# This script removes v25.2 references and keeps only v26.1

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  DevExpress Version Conflict Fixer" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if Visual Studio is running
$vsProcesses = Get-Process -Name "devenv" -ErrorAction SilentlyContinue
if ($vsProcesses) {
	Write-Host "WARNING: Visual Studio is currently running!" -ForegroundColor Yellow
	Write-Host "You MUST close Visual Studio before running this script." -ForegroundColor Yellow
	Write-Host ""
	$response = Read-Host "Have you closed Visual Studio? (yes/no)"
	if ($response -ne "yes") {
		Write-Host "Please close Visual Studio and run this script again." -ForegroundColor Red
		exit 1
	}
}

$projectFile = "RockOrePropertiesDatabase.csproj"

if (-not (Test-Path $projectFile)) {
	Write-Host "ERROR: Project file not found!" -ForegroundColor Red
	Write-Host "Make sure you're running this from the project directory." -ForegroundColor Yellow
	exit 1
}

Write-Host "Found project file: $projectFile" -ForegroundColor Green

# Check if file is locked
try {
	$fileStream = [System.IO.File]::Open($projectFile, 'Open', 'ReadWrite', 'None')
	$fileStream.Close()
	$fileStream.Dispose()
} catch {
	Write-Host "ERROR: Project file is locked (Visual Studio may still be running)" -ForegroundColor Red
	Write-Host "Close Visual Studio completely and try again." -ForegroundColor Yellow
	exit 1
}

# Backup the project file
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$backupFile = "$projectFile.backup_$timestamp"
Copy-Item $projectFile $backupFile -Force
Write-Host "Created backup: $backupFile" -ForegroundColor Green
Write-Host ""

# Read the project file
Write-Host "Reading project file..." -ForegroundColor Cyan
$content = Get-Content $projectFile -Raw

# Count v25.2 references
$v25Count = ([regex]::Matches($content, "DevExpress.*v25\.2")).Count
Write-Host "Found $v25Count DevExpress v25.2 references to remove" -ForegroundColor Yellow

# Remove v25.2 references - line by line approach
$lines = Get-Content $projectFile
$newLines = New-Object System.Collections.ArrayList

$skipNext = $false
foreach ($line in $lines) {
	if ($skipNext) {
		$skipNext = $false
		continue
	}

	# Skip v25.2 reference lines
	if ($line -match 'DevExpress.*v25\.2') {
		Write-Host "Removing: $($line.Trim())" -ForegroundColor DarkGray
		continue
	}

	[void]$newLines.Add($line)
}

# Save the updated project file
Write-Host ""
Write-Host "Writing updated project file..." -ForegroundColor Cyan
$newLines | Set-Content -Path $projectFile

# Verify the fix
$updatedContent = Get-Content $projectFile -Raw
$remainingV25 = ([regex]::Matches($updatedContent, "DevExpress.*v25\.2")).Count
$v26Count = ([regex]::Matches($updatedContent, "DevExpress.*v26\.1")).Count

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "          Fix Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Results:" -ForegroundColor White
Write-Host "  - Removed: $v25Count v25.2 references" -ForegroundColor Green
Write-Host "  - Remaining v25.2: $remainingV25" -ForegroundColor $(if ($remainingV25 -eq 0) { "Green" } else { "Red" })
Write-Host "  - v26.1 references: $v26Count" -ForegroundColor Green
Write-Host "  - Backup saved: $backupFile" -ForegroundColor Cyan
Write-Host ""

if ($remainingV25 -eq 0) {
	Write-Host "✓ All v25.2 references successfully removed!" -ForegroundColor Green
} else {
	Write-Host "⚠ Warning: Some v25.2 references may remain" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Next Steps:" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "1. Open Visual Studio" -ForegroundColor White
Write-Host "2. Open the solution" -ForegroundColor White
Write-Host "3. Build → Rebuild Solution" -ForegroundColor White
Write-Host "4. Verify 0 errors" -ForegroundColor White
Write-Host ""
Write-Host "If you need to restore the backup:" -ForegroundColor Yellow
Write-Host "  Copy-Item '$backupFile' '$projectFile' -Force" -ForegroundColor Gray
Write-Host ""
