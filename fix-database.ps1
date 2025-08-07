# PowerShell script to fix database schema
# This script adds the Email column to the Students table

param(
    [string]$Server = "DESKTOP-OLQB8GV\SQLEXPRESS",
    [string]$Database = "MVC_LabDB"
)

Write-Host "Fixing database schema..." -ForegroundColor Green

$sqlCommand = @"
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Students' AND COLUMN_NAME = 'Email')
BEGIN
    ALTER TABLE Students ADD Email NVARCHAR(MAX) NULL;
    PRINT 'Email column added to Students table successfully';
END
ELSE
BEGIN
    PRINT 'Email column already exists in Students table';
END
"@

try {
    # Create connection string
    $connectionString = "Server=$Server;Database=$Database;Trusted_Connection=True;TrustServerCertificate=True;"
    
    # Create SQL connection
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    
    # Create command
    $command = New-Object System.Data.SqlClient.SqlCommand($sqlCommand, $connection)
    
    # Execute command
    $result = $command.ExecuteNonQuery()
    
    Write-Host "Database schema updated successfully!" -ForegroundColor Green
    Write-Host "You can now run the application without errors." -ForegroundColor Yellow
    
    $connection.Close()
}
catch {
    Write-Host "Error updating database schema: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Please check your SQL Server connection and try again." -ForegroundColor Yellow
}
finally {
    if ($connection -and $connection.State -eq 'Open') {
        $connection.Close()
    }
} 