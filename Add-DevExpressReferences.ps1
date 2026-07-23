# PowerShell script to add DevExpress references to RockOrePropertiesDatabase.csproj
# IMPORTANT: Close Visual Studio before running this script!

$projectFile = "RockOrePropertiesDatabase.csproj"

Write-Host "Adding DevExpress v26.1 references to $projectFile..." -ForegroundColor Green

# Read the project file
$content = Get-Content $projectFile -Raw

# Define the references to add
$devExpressRefs = @"
	<Reference Include="DevExpress.Data.v26.1, Version=26.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a, processorArchitecture=MSIL">
	  <SpecificVersion>False</SpecificVersion>
	</Reference>
	<Reference Include="DevExpress.Utils.v26.1, Version=26.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a, processorArchitecture=MSIL">
	  <SpecificVersion>False</SpecificVersion>
	</Reference>
	<Reference Include="DevExpress.XtraEditors.v26.1, Version=26.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a, processorArchitecture=MSIL">
	  <SpecificVersion>False</SpecificVersion>
	</Reference>
"@

# Check if references already exist
if ($content -match "DevExpress\.XtraEditors\.v26\.1") {
	Write-Host "DevExpress references already exist in the project file." -ForegroundColor Yellow
	exit 0
}

# Find the location to insert (after System.Xml reference, before </ItemGroup>)
$pattern = '(<Reference Include="System\.Xml" />)\s*(</ItemGroup>)'
$replacement = "`$1`r`n$devExpressRefs`r`n    `$2"

if ($content -match $pattern) {
	$newContent = $content -replace $pattern, $replacement

	# Save the modified project file
	Set-Content -Path $projectFile -Value $newContent -NoNewline

	Write-Host "Successfully added DevExpress references!" -ForegroundColor Green
	Write-Host ""
	Write-Host "Next steps:" -ForegroundColor Cyan
	Write-Host "1. Reopen the solution in Visual Studio"
	Write-Host "2. Rebuild the solution (Ctrl+Shift+B)"
	Write-Host ""
} else {
	Write-Host "ERROR: Could not find the insertion point in the project file." -ForegroundColor Red
	Write-Host "You may need to add the references manually through Visual Studio." -ForegroundColor Yellow
	exit 1
}
