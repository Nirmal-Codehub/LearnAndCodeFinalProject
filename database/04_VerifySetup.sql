-- ============================================================
-- PRM Tool - Verify Database Setup
-- Run this on PRMToolDb to confirm everything is set up correctly
-- ============================================================

USE PRMToolDb;
GO

PRINT '========================================';
PRINT 'CHECK 1: Database exists and is selected';
PRINT '========================================';
SELECT DB_NAME() AS CurrentDatabase;
GO

PRINT '========================================';
PRINT 'CHECK 2: All 11 tables exist';
PRINT '========================================';
SELECT
    TABLE_NAME,
    'EXISTS' AS Status
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

PRINT '========================================';
PRINT 'CHECK 3: Expected vs actual table count';
PRINT '========================================';
SELECT COUNT(*) AS TotalTables, '11 expected' AS Expected
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';
GO

PRINT '========================================';
PRINT 'CHECK 4: Seed data - Admin user exists';
PRINT '========================================';
SELECT
    Username,
    Email,
    Role,
    IsActive,
    ForcePasswordChange,
    'Password is: Admin@1234 (hashed)' AS Note
FROM Users
WHERE Username = 'admin';
GO

PRINT '========================================';
PRINT 'CHECK 5: SystemConfigurations seed rows';
PRINT '========================================';
SELECT [Key], [Value] FROM SystemConfigurations ORDER BY [Key];
GO

PRINT '========================================';
PRINT 'CHECK 6: Constraints on key tables';
PRINT '========================================';
SELECT
    tc.TABLE_NAME,
    tc.CONSTRAINT_NAME,
    tc.CONSTRAINT_TYPE
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
WHERE tc.CONSTRAINT_TYPE IN ('CHECK', 'UNIQUE', 'FOREIGN KEY')
ORDER BY tc.TABLE_NAME, tc.CONSTRAINT_TYPE;
GO

PRINT '========================================';
PRINT 'DONE - If you see data above, setup is OK';
PRINT '========================================';
