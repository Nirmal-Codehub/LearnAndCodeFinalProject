-- ============================================================
-- PRM Tool - Step 3: Seed Data
-- Run this AFTER 02_CreateTables.sql
-- NOTE: The API seeds the admin user automatically on first run
--       via DatabaseSeeder.cs (BCrypt hash is generated at runtime).
--       Use this script ONLY if you need to reset or manually inspect.
--
-- Default Admin credentials: admin / Admin@1234
-- The hash below is BCrypt of "Admin@1234" (work factor 10)
-- ============================================================

USE PRMToolDb;
GO

-- Admin User
-- NOTE: Do NOT insert the admin user from this script.
-- The API's DatabaseSeeder.cs handles admin creation on startup
-- using BCrypt.Net to generate a proper password hash at runtime.
-- If you need to reset the admin, run:
--   DELETE FROM Users WHERE Username = 'admin';
-- Then restart the API and it will recreate it with password: Admin@1234
PRINT 'Admin user is seeded automatically by the API on first startup (DatabaseSeeder.cs).';

-- System Configuration defaults
IF NOT EXISTS (SELECT 1 FROM [dbo].[SystemConfigurations] WHERE [Key] = 'LLMProvider')
    INSERT INTO [dbo].[SystemConfigurations] ([Key], [Value], [UpdatedAt]) VALUES ('LLMProvider', 'Gemini', GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM [dbo].[SystemConfigurations] WHERE [Key] = 'LLMApiKey')
    INSERT INTO [dbo].[SystemConfigurations] ([Key], [Value], [UpdatedAt]) VALUES ('LLMApiKey', '', GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM [dbo].[SystemConfigurations] WHERE [Key] = 'SchedulerInterval')
    INSERT INTO [dbo].[SystemConfigurations] ([Key], [Value], [UpdatedAt]) VALUES ('SchedulerInterval', '4', GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM [dbo].[SystemConfigurations] WHERE [Key] = 'MaxWeeklyHours')
    INSERT INTO [dbo].[SystemConfigurations] ([Key], [Value], [UpdatedAt]) VALUES ('MaxWeeklyHours', '40', GETUTCDATE());

PRINT 'SystemConfigurations seeded.';
GO
