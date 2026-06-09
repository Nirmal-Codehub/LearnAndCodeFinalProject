# ============================================================
# PRM Tool - Test SQL Server Connection
# Run this from the project root to verify the app can connect
# ============================================================

Write-Host ""
Write-Host "PRM Tool - Database Connection Test" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Write-Host ""

# Read the connection string from appsettings.json
$appSettingsPath = "src\PRM.API\appsettings.json"

if (-not (Test-Path $appSettingsPath)) {
    Write-Host "[ERROR] Cannot find appsettings.json at: $appSettingsPath" -ForegroundColor Red
    Write-Host "        Make sure you are running this from the project root folder." -ForegroundColor Yellow
    exit 1
}

$appSettings = Get-Content $appSettingsPath -Raw | ConvertFrom-Json
$connectionString = $appSettings.ConnectionStrings.DefaultConnection

Write-Host "Connection string found in appsettings.json:" -ForegroundColor Gray
Write-Host "  $connectionString" -ForegroundColor White
Write-Host ""

# Parse server name from connection string
$serverMatch = [regex]::Match($connectionString, 'Server=([^;]+)')
$dbMatch     = [regex]::Match($connectionString, 'Database=([^;]+)')

$serverName = if ($serverMatch.Success) { $serverMatch.Groups[1].Value } else { "(localdb)\mssqllocaldb" }
$dbName     = if ($dbMatch.Success)     { $dbMatch.Groups[1].Value }     else { "PRMToolDb" }

Write-Host "Server : $serverName" -ForegroundColor Gray
Write-Host "Database: $dbName" -ForegroundColor Gray
Write-Host ""

# Test 1 - Check if sqlcmd is available
Write-Host "Test 1: Checking sqlcmd availability..." -ForegroundColor Yellow
$sqlcmdPath = Get-Command sqlcmd -ErrorAction SilentlyContinue
if (-not $sqlcmdPath) {
    Write-Host "  [SKIP] sqlcmd not found in PATH." -ForegroundColor Yellow
    Write-Host "         Install SQL Server tools or use Option B below." -ForegroundColor Yellow
    Write-Host ""
} else {
    Write-Host "  [OK] sqlcmd found at: $($sqlcmdPath.Source)" -ForegroundColor Green
    Write-Host ""

    # Test 2 - Try to connect and check database exists
    Write-Host "Test 2: Connecting to SQL Server..." -ForegroundColor Yellow
    $result = sqlcmd -S $serverName -Q "SELECT name FROM sys.databases WHERE name = '$dbName'" -h -1 2>&1

    if ($LASTEXITCODE -ne 0) {
        Write-Host "  [FAIL] Cannot connect to server: $serverName" -ForegroundColor Red
        Write-Host "         Error: $result" -ForegroundColor Red
        Write-Host ""
        Write-Host "  Possible fixes:" -ForegroundColor Yellow
        Write-Host "  - If using LocalDB: run 'sqllocaldb start mssqllocaldb' in terminal" -ForegroundColor Yellow
        Write-Host "  - If using SQL Express: make sure SQL Server service is running" -ForegroundColor Yellow
        Write-Host "  - Update Server= in appsettings.json to match your SQL Server instance" -ForegroundColor Yellow
        exit 1
    }

    $dbExists = $result -match $dbName
    if ($dbExists) {
        Write-Host "  [OK] Connected to SQL Server. Database '$dbName' found." -ForegroundColor Green
    } else {
        Write-Host "  [FAIL] Connected but database '$dbName' does not exist." -ForegroundColor Red
        Write-Host "         Run database\01_CreateDatabase.sql first." -ForegroundColor Yellow
        exit 1
    }
    Write-Host ""

    # Test 3 - Check table count
    Write-Host "Test 3: Checking tables..." -ForegroundColor Yellow
    $tableCount = sqlcmd -S $serverName -d $dbName -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'" -h -1 2>&1
    $tableCount = ($tableCount | Where-Object { $_ -match '^\s*\d+\s*$' } | Select-Object -First 1).Trim()

    if ($tableCount -eq "11") {
        Write-Host "  [OK] All 11 tables found." -ForegroundColor Green
    } elseif ($tableCount -gt 0) {
        Write-Host "  [WARN] Found $tableCount tables, expected 11." -ForegroundColor Yellow
        Write-Host "         Some tables may be missing. Re-run database\02_CreateTables.sql." -ForegroundColor Yellow
    } else {
        Write-Host "  [FAIL] No tables found in '$dbName'." -ForegroundColor Red
        Write-Host "         Run database\02_CreateTables.sql to create the tables." -ForegroundColor Yellow
        exit 1
    }
    Write-Host ""

    # Test 4 - Check admin user seed
    Write-Host "Test 4: Checking seed data (admin user)..." -ForegroundColor Yellow
    $adminExists = sqlcmd -S $serverName -d $dbName -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM Users WHERE Username='admin'" -h -1 2>&1
    $adminExists = ($adminExists | Where-Object { $_ -match '^\s*\d+\s*$' } | Select-Object -First 1).Trim()

    if ($adminExists -eq "1") {
        Write-Host "  [OK] Admin user exists. Login: admin / Admin@1234" -ForegroundColor Green
    } else {
        Write-Host "  [WARN] Admin user not found." -ForegroundColor Yellow
        Write-Host "         Run database\03_SeedData.sql, or just start the API - it seeds automatically." -ForegroundColor Yellow
    }
    Write-Host ""

    # Test 5 - Check SystemConfigurations
    Write-Host "Test 5: Checking SystemConfigurations seed rows..." -ForegroundColor Yellow
    $configCount = sqlcmd -S $serverName -d $dbName -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM SystemConfigurations" -h -1 2>&1
    $configCount = ($configCount | Where-Object { $_ -match '^\s*\d+\s*$' } | Select-Object -First 1).Trim()

    if ($configCount -ge "4") {
        Write-Host "  [OK] SystemConfigurations has $configCount rows." -ForegroundColor Green
    } else {
        Write-Host "  [WARN] Only $configCount config rows found, expected 4." -ForegroundColor Yellow
        Write-Host "         Re-run database\03_SeedData.sql." -ForegroundColor Yellow
    }
    Write-Host ""
}

# Summary
Write-Host "====================================" -ForegroundColor Cyan
Write-Host "Next step: Start the API and confirm" -ForegroundColor Cyan
Write-Host ""
Write-Host "  cd src\PRM.API" -ForegroundColor White
Write-Host "  dotnet run" -ForegroundColor White
Write-Host ""
Write-Host "If it starts without errors, the connection is working." -ForegroundColor Gray
Write-Host "If you see 'Cannot open database', check the Server= value in appsettings.json." -ForegroundColor Gray
Write-Host ""
