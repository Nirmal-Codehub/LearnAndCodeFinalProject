-- ============================================================
-- PRM Tool - Step 1: Create Database
-- Run this script connected to the master database
-- ============================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PRMToolDb')
BEGIN
    CREATE DATABASE PRMToolDb;
    PRINT 'Database PRMToolDb created.';
END
ELSE
BEGIN
    PRINT 'Database PRMToolDb already exists.';
END

GO
