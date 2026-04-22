# Export RockData database to Excel - Vertical Format
$dbPath = "$env:APPDATA\RockOrePropertiesDatabase\RockData.db"
$excelPath = "C:\Users\chris\source\repos\chrispreston1225\RockOrePropertiesDatabase_15042026\RockData_Export.xlsx"

# Load SQLite assembly
Add-Type -Path "C:\Users\chris\source\repos\chrispreston1225\RockOrePropertiesDatabase_15042026\bin\x64\Debug\System.Data.SQLite.dll"

# Create Excel application
$excel = New-Object -ComObject Excel.Application
$excel.Visible = $false
$excel.DisplayAlerts = $false

# Create workbook
$workbook = $excel.Workbooks.Add()

# Connect to database
$conn = New-Object System.Data.SQLite.SQLiteConnection("Data Source=$dbPath;Version=3;")
$conn.Open()

# Get all data
$cmd = New-Object System.Data.SQLite.SQLiteCommand("SELECT * FROM RockData", $conn)
$adapter = New-Object System.Data.SQLite.SQLiteDataAdapter($cmd)
$dataTable = New-Object System.Data.DataTable
$adapter.Fill($dataTable) | Out-Null

Write-Host "Found $($dataTable.Rows.Count) rows in database"

# Get column names
$columnNames = @()
foreach ($column in $dataTable.Columns) {
    $columnNames += $column.ColumnName
}

# Create a sheet for each record
$recordNum = 1
foreach ($dataRow in $dataTable.Rows) {
    # Add new worksheet or use existing
    if ($recordNum -eq 1) {
        $worksheet = $workbook.Worksheets.Item(1)
    } else {
        $worksheet = $workbook.Worksheets.Add([System.Reflection.Missing]::Value, $workbook.Worksheets.Item($workbook.Worksheets.Count))
    }

    # Name the worksheet
    $rockName = $dataRow["RockName"]
    if ($rockName -ne [DBNull]::Value -and $rockName -ne $null -and $rockName.ToString().Trim() -ne "") {
        $sheetName = $rockName.ToString().Substring(0, [Math]::Min(31, $rockName.ToString().Length))
        # Remove invalid characters
        $sheetName = $sheetName -replace '[\\\/\*\?\[\]]', '_'
        $worksheet.Name = $sheetName
    } else {
        $worksheet.Name = "Record_$recordNum"
    }

    # Write headers
    $worksheet.Cells.Item(1, 1) = "#"
    $worksheet.Cells.Item(1, 1).Font.Bold = $true
    $worksheet.Cells.Item(1, 2) = "Parameter"
    $worksheet.Cells.Item(1, 2).Font.Bold = $true
    $worksheet.Cells.Item(1, 3) = "Value"
    $worksheet.Cells.Item(1, 3).Font.Bold = $true

    # Write data vertically
    $row = 2
    $num = 1
    foreach ($columnName in $columnNames) {
        $worksheet.Cells.Item($row, 1) = $num
        $worksheet.Cells.Item($row, 2) = $columnName

        $value = $dataRow[$columnName]
        if ($value -ne [DBNull]::Value) {
            $worksheet.Cells.Item($row, 3) = $value
        }

        $row++
        $num++
    }

    # Auto-fit columns
    $usedRange = $worksheet.UsedRange
    $usedRange.Columns.AutoFit() | Out-Null

    # Add some formatting
    $worksheet.Columns.Item(2).Font.Bold = $true
    $worksheet.Columns.Item(2).HorizontalAlignment = -4152  # xlRight

    $recordNum++
}

# Save and close
$workbook.SaveAs($excelPath)
$workbook.Close()
$excel.Quit()

# Cleanup COM objects
[System.Runtime.Interopservices.Marshal]::ReleaseComObject($workbook) | Out-Null
[System.Runtime.Interopservices.Marshal]::ReleaseComObject($excel) | Out-Null
[System.GC]::Collect()
[System.GC]::WaitForPendingFinalizers()

# Close database connection
$conn.Close()

Write-Host "Excel file created successfully at: $excelPath"
Write-Host "Created $($recordNum - 1) sheets, one for each record"
