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

-- Admin User (only insert if not already present)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Username] = 'admin')
BEGIN
    INSERT INTO [dbo].[Users]
        ([Username], [Email], [FullName], [PasswordHash], [Role], [IsActive], [ForcePasswordChange], [CreatedAt], [UpdatedAt])
    VALUES
        ('admin', 'admin@prmtool.local', 'System Administrator',
         '$2a$10$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LPVd/QB.zOW', -- Admin@1234
         'Admin', 1, 1, GETUTCDATE(), GETUTCDATE());

    PRINT 'Admin user seeded. Username: admin  Password: Admin@1234';
    PRINT 'WARNING: Change this password on first login!';
END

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
