-- ================================================================
--  07_SeedDeepkaTeam.sql
--  Seed data for "deepka" manager and 3 team members.
--  Safe to re-run — IF NOT EXISTS guards on every insert.
--
--  Prerequisites:
--    * deepka must already exist as a User (created via Admin UI)
--    * 06_SeedDummyData.sql must have been run first (Skills exist)
--
--  New team member passwords: Admin@1234
-- ================================================================
USE PRMToolDb;
GO

-- ================================================================
-- STEP 0: Resolve deepka's User ID
-- ================================================================
DECLARE @deepkaUserId INT;
SELECT @deepkaUserId = Id FROM Users WHERE Username LIKE '%deepka%';

IF @deepkaUserId IS NULL
BEGIN
    PRINT 'ERROR: No user with username containing ''deepka'' was found.';
    PRINT 'Please create the deepka user from the Admin UI first, then re-run this script.';
    RETURN;
END

PRINT 'Found deepka User ID: ' + CAST(@deepkaUserId AS VARCHAR);

-- ================================================================
-- STEP 1: deepka Employee profile  (Manager, no manager above)
-- ================================================================
IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = @deepkaUserId)
BEGIN
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    SELECT @deepkaUserId, u.FullName, 'Engineering', 'Bench', NULL, 1, GETDATE(), GETDATE()
    FROM   Users u WHERE u.Id = @deepkaUserId;
    PRINT 'deepka Employee record created.';
END
ELSE
    PRINT 'deepka Employee record already exists — skipping.';
GO

-- ================================================================
-- STEP 2: Three new team member Users (password = Admin@1234)
--   Hash: $2a$11$mNLnnLmqXXppmV10rm1F9ed0Eaekig5ET.3XblJbwe2IcSAF4lvhq
-- ================================================================
DECLARE @hash NVARCHAR(500) = '$2a$11$mNLnnLmqXXppmV10rm1F9ed0Eaekig5ET.3XblJbwe2IcSAF4lvhq';

-- Ananya Reddy — Frontend specialist
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'ananya.r')
BEGIN
    INSERT INTO Users (Username, Email, FullName, PasswordHash, Role, IsActive, ForcePasswordChange, CreatedAt, UpdatedAt)
    VALUES ('ananya.r', 'ananya.r@prmtool.local', 'Ananya Reddy', @hash, 'Employee', 1, 0, GETDATE(), GETDATE());
    PRINT 'User ananya.r created.';
END

-- Karan Sinha — Python/backend specialist
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'karan.s')
BEGIN
    INSERT INTO Users (Username, Email, FullName, PasswordHash, Role, IsActive, ForcePasswordChange, CreatedAt, UpdatedAt)
    VALUES ('karan.s', 'karan.s@prmtool.local', 'Karan Sinha', @hash, 'Employee', 1, 0, GETDATE(), GETDATE());
    PRINT 'User karan.s created.';
END

-- Meera Varma — QA / test automation specialist
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'meera.v')
BEGIN
    INSERT INTO Users (Username, Email, FullName, PasswordHash, Role, IsActive, ForcePasswordChange, CreatedAt, UpdatedAt)
    VALUES ('meera.v', 'meera.v@prmtool.local', 'Meera Varma', @hash, 'Employee', 1, 0, GETDATE(), GETDATE());
    PRINT 'User meera.v created.';
END
GO

-- ================================================================
-- STEP 3: Employee records for team members (ManagerId = deepka)
-- ================================================================
DECLARE @deepkaUserId INT;
SELECT @deepkaUserId = Id FROM Users WHERE Username LIKE '%deepka%';

DECLARE @ananyaUserId INT = (SELECT Id FROM Users WHERE Username = 'ananya.r');
DECLARE @karanUserId  INT = (SELECT Id FROM Users WHERE Username = 'karan.s');
DECLARE @meeraUserId  INT = (SELECT Id FROM Users WHERE Username = 'meera.v');

IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = @ananyaUserId)
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    VALUES (@ananyaUserId, 'Ananya Reddy', 'Frontend', 'Bench', @deepkaUserId, 1, GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = @karanUserId)
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    VALUES (@karanUserId, 'Karan Sinha', 'Engineering', 'Bench', @deepkaUserId, 1, GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = @meeraUserId)
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    VALUES (@meeraUserId, 'Meera Varma', 'QA', 'Bench', @deepkaUserId, 1, GETDATE(), GETDATE());
GO

-- ================================================================
-- STEP 4: Additional skills not in 06_SeedDummyData.sql
-- ================================================================
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'TypeScript')
    INSERT INTO Skills (Name, Category) VALUES ('TypeScript', 'Frontend');

IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Django')
    INSERT INTO Skills (Name, Category) VALUES ('Django', 'Backend');

IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'PostgreSQL')
    INSERT INTO Skills (Name, Category) VALUES ('PostgreSQL', 'Backend');

IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Vue.js')
    INSERT INTO Skills (Name, Category) VALUES ('Vue.js', 'Frontend');

IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Cypress')
    INSERT INTO Skills (Name, Category) VALUES ('Cypress', 'QA');
GO

-- ================================================================
-- STEP 5: Employee Skills
-- ================================================================
DECLARE @ananyaEmpId INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='ananya.r'));
DECLARE @karanEmpId  INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='karan.s'));
DECLARE @meeraEmpId  INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='meera.v'));

-- Ananya: React Advanced, TypeScript Advanced, Angular Intermediate, Vue.js Beginner
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@ananyaEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='React'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@ananyaEmpId, (SELECT Id FROM Skills WHERE Name='React'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@ananyaEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='TypeScript'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@ananyaEmpId, (SELECT Id FROM Skills WHERE Name='TypeScript'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@ananyaEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='Angular'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@ananyaEmpId, (SELECT Id FROM Skills WHERE Name='Angular'), 'Intermediate', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@ananyaEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='Vue.js'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@ananyaEmpId, (SELECT Id FROM Skills WHERE Name='Vue.js'), 'Beginner', GETDATE());

-- Karan: Python Advanced, Django Advanced, PostgreSQL Intermediate, Docker Intermediate
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@karanEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='Python'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@karanEmpId, (SELECT Id FROM Skills WHERE Name='Python'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@karanEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='Django'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@karanEmpId, (SELECT Id FROM Skills WHERE Name='Django'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@karanEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='PostgreSQL'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@karanEmpId, (SELECT Id FROM Skills WHERE Name='PostgreSQL'), 'Intermediate', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@karanEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='Docker'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@karanEmpId, (SELECT Id FROM Skills WHERE Name='Docker'), 'Intermediate', GETDATE());

-- Meera: Selenium Advanced, Cypress Advanced, Jest Intermediate, Docker Beginner
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@meeraEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='Selenium'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@meeraEmpId, (SELECT Id FROM Skills WHERE Name='Selenium'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@meeraEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='Cypress'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@meeraEmpId, (SELECT Id FROM Skills WHERE Name='Cypress'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@meeraEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='Jest'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@meeraEmpId, (SELECT Id FROM Skills WHERE Name='Jest'), 'Intermediate', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId=@meeraEmpId AND SkillId=(SELECT Id FROM Skills WHERE Name='Docker'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES (@meeraEmpId, (SELECT Id FROM Skills WHERE Name='Docker'), 'Beginner', GETDATE());
GO

-- ================================================================
-- STEP 6: Project managed by deepka
-- ================================================================
DECLARE @deepkaUserId INT;
SELECT @deepkaUserId = Id FROM Users WHERE Username LIKE '%deepka%';

IF NOT EXISTS (SELECT 1 FROM Projects WHERE Name = 'CloudSync Portal')
    INSERT INTO Projects (Name, Description, StartDate, EndDate, Status, ManagerId, TotalStoryPoints, Health, CreatedAt, UpdatedAt)
    VALUES ('CloudSync Portal', 'Cloud-based file sync and collaboration platform', '2026-03-01', '2026-12-31',
            'Active', @deepkaUserId, 90, 'OnTrack', GETDATE(), GETDATE());
GO

-- ================================================================
-- STEP 7: Milestones for CloudSync Portal
-- ================================================================
IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId=(SELECT Id FROM Projects WHERE Name='CloudSync Portal') AND Title='Architecture & Setup')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Projects WHERE Name='CloudSync Portal'), 'Architecture & Setup', '2026-04-30', 20, 'Done', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId=(SELECT Id FROM Projects WHERE Name='CloudSync Portal') AND Title='Core Sync Engine')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Projects WHERE Name='CloudSync Portal'), 'Core Sync Engine', '2026-08-31', 45, 'InProgress', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId=(SELECT Id FROM Projects WHERE Name='CloudSync Portal') AND Title='UI & Integration Testing')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Projects WHERE Name='CloudSync Portal'), 'UI & Integration Testing', '2026-12-31', 25, 'NotStarted', GETDATE(), GETDATE());
GO

-- ================================================================
-- STEP 8: Allocations (partial — leaves free capacity for AI to find)
--   Ananya: 60% on CloudSync  →  40% free
--   Karan:  50% on CloudSync  →  50% free
--   Meera:  30% on CloudSync  →  70% free
-- ================================================================
DECLARE @ananyaEmpId INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='ananya.r'));
DECLARE @karanEmpId  INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='karan.s'));
DECLARE @meeraEmpId  INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='meera.v'));
DECLARE @cloudSyncId INT = (SELECT Id FROM Projects WHERE Name='CloudSync Portal');

IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId=@ananyaEmpId AND ProjectId=@cloudSyncId)
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES (@ananyaEmpId, @cloudSyncId, 60, '2026-03-01', '2099-12-31', 1, GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId=@karanEmpId AND ProjectId=@cloudSyncId)
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES (@karanEmpId, @cloudSyncId, 50, '2026-03-01', '2099-12-31', 1, GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId=@meeraEmpId AND ProjectId=@cloudSyncId)
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES (@meeraEmpId, @cloudSyncId, 30, '2026-03-01', '2099-12-31', 1, GETDATE(), GETDATE());

-- Mark allocated team members as Allocated
UPDATE Employees
SET    Status = 'Allocated', UpdatedAt = GETDATE()
WHERE  UserId IN (
    (SELECT Id FROM Users WHERE Username='ananya.r'),
    (SELECT Id FROM Users WHERE Username='karan.s'),
    (SELECT Id FROM Users WHERE Username='meera.v')
);
GO

-- ================================================================
-- STEP 9: Timesheets  (3 recent weeks)
-- ================================================================
DECLARE @ananyaEmpId INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='ananya.r'));
DECLARE @karanEmpId  INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='karan.s'));
DECLARE @meeraEmpId  INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='meera.v'));

-- ---- Week 2026-05-26 ----------------------------------------
IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId=@ananyaEmpId AND WeekStartDate='2026-05-26')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES (@ananyaEmpId, '2026-05-26', 40.0, 'Submitted', '2026-05-30 16:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId=@karanEmpId AND WeekStartDate='2026-05-26')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES (@karanEmpId, '2026-05-26', 38.0, 'Submitted', '2026-05-30 17:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId=@meeraEmpId AND WeekStartDate='2026-05-26')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES (@meeraEmpId, '2026-05-26', 35.0, 'Submitted', '2026-05-30 17:30', GETDATE());

-- ---- Week 2026-06-02 ----------------------------------------
IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId=@ananyaEmpId AND WeekStartDate='2026-06-02')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES (@ananyaEmpId, '2026-06-02', 42.0, 'Submitted', '2026-06-06 16:30', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId=@karanEmpId AND WeekStartDate='2026-06-02')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES (@karanEmpId, '2026-06-02', 40.0, 'Submitted', '2026-06-06 17:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId=@meeraEmpId AND WeekStartDate='2026-06-02')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES (@meeraEmpId, '2026-06-02', 0.0, 'Missed', NULL, GETDATE());

-- ---- Week 2026-06-09 ----------------------------------------
IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId=@ananyaEmpId AND WeekStartDate='2026-06-09')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES (@ananyaEmpId, '2026-06-09', 40.0, 'Submitted', '2026-06-11 17:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId=@karanEmpId AND WeekStartDate='2026-06-09')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES (@karanEmpId, '2026-06-09', 36.0, 'Submitted', '2026-06-11 16:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId=@meeraEmpId AND WeekStartDate='2026-06-09')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES (@meeraEmpId, '2026-06-09', 38.0, 'Submitted', '2026-06-11 17:30', GETDATE());
GO

-- ================================================================
-- STEP 10: Timesheet Entries
-- ================================================================
DECLARE @ananyaEmpId INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='ananya.r'));
DECLARE @karanEmpId  INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='karan.s'));
DECLARE @meeraEmpId  INT = (SELECT Id FROM Employees WHERE UserId = (SELECT Id FROM Users WHERE Username='meera.v'));
DECLARE @cloudSyncId INT = (SELECT Id FROM Projects WHERE Name='CloudSync Portal');

-- Ananya Week 1 (60% = 24h on CloudSync)
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId=(SELECT Id FROM Timesheets WHERE EmployeeId=@ananyaEmpId AND WeekStartDate='2026-05-26'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES ((SELECT Id FROM Timesheets WHERE EmployeeId=@ananyaEmpId AND WeekStartDate='2026-05-26'), @cloudSyncId, 24.0, GETDATE());

-- Karan Week 1 (50% = 19h on CloudSync)
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId=(SELECT Id FROM Timesheets WHERE EmployeeId=@karanEmpId AND WeekStartDate='2026-05-26'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES ((SELECT Id FROM Timesheets WHERE EmployeeId=@karanEmpId AND WeekStartDate='2026-05-26'), @cloudSyncId, 19.0, GETDATE());

-- Meera Week 1 (30% = 12h on CloudSync)
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId=(SELECT Id FROM Timesheets WHERE EmployeeId=@meeraEmpId AND WeekStartDate='2026-05-26'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES ((SELECT Id FROM Timesheets WHERE EmployeeId=@meeraEmpId AND WeekStartDate='2026-05-26'), @cloudSyncId, 12.0, GETDATE());

-- Ananya Week 2
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId=(SELECT Id FROM Timesheets WHERE EmployeeId=@ananyaEmpId AND WeekStartDate='2026-06-02'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES ((SELECT Id FROM Timesheets WHERE EmployeeId=@ananyaEmpId AND WeekStartDate='2026-06-02'), @cloudSyncId, 25.0, GETDATE());

-- Karan Week 2
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId=(SELECT Id FROM Timesheets WHERE EmployeeId=@karanEmpId AND WeekStartDate='2026-06-02'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES ((SELECT Id FROM Timesheets WHERE EmployeeId=@karanEmpId AND WeekStartDate='2026-06-02'), @cloudSyncId, 20.0, GETDATE());

-- Meera Week 2 was Missed — no entries

-- Ananya Week 3
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId=(SELECT Id FROM Timesheets WHERE EmployeeId=@ananyaEmpId AND WeekStartDate='2026-06-09'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES ((SELECT Id FROM Timesheets WHERE EmployeeId=@ananyaEmpId AND WeekStartDate='2026-06-09'), @cloudSyncId, 24.0, GETDATE());

-- Karan Week 3
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId=(SELECT Id FROM Timesheets WHERE EmployeeId=@karanEmpId AND WeekStartDate='2026-06-09'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES ((SELECT Id FROM Timesheets WHERE EmployeeId=@karanEmpId AND WeekStartDate='2026-06-09'), @cloudSyncId, 18.0, GETDATE());

-- Meera Week 3
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId=(SELECT Id FROM Timesheets WHERE EmployeeId=@meeraEmpId AND WeekStartDate='2026-06-09'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES ((SELECT Id FROM Timesheets WHERE EmployeeId=@meeraEmpId AND WeekStartDate='2026-06-09'), @cloudSyncId, 12.0, GETDATE());
GO

-- ================================================================
-- STEP 11: Activity Tags
-- ================================================================
-- Ananya — frontend work tags
IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='ananya.r'))
    AND ts.WeekStartDate='2026-05-26'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'react-components', GETDATE()
    FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='ananya.r'))
    AND ts.WeekStartDate='2026-05-26';

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='ananya.r'))
    AND ts.WeekStartDate='2026-06-02'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'ui-development', GETDATE()
    FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='ananya.r'))
    AND ts.WeekStartDate='2026-06-02';

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='ananya.r'))
    AND ts.WeekStartDate='2026-06-09'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'typescript-refactor', GETDATE()
    FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='ananya.r'))
    AND ts.WeekStartDate='2026-06-09';

-- Karan — backend/Python tags
IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='karan.s'))
    AND ts.WeekStartDate='2026-05-26'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'python-backend', GETDATE()
    FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='karan.s'))
    AND ts.WeekStartDate='2026-05-26';

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='karan.s'))
    AND ts.WeekStartDate='2026-06-02'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'api-development', GETDATE()
    FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='karan.s'))
    AND ts.WeekStartDate='2026-06-02';

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='karan.s'))
    AND ts.WeekStartDate='2026-06-09'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'django-integration', GETDATE()
    FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='karan.s'))
    AND ts.WeekStartDate='2026-06-09';

-- Meera — QA/testing tags
IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='meera.v'))
    AND ts.WeekStartDate='2026-05-26'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'test-automation', GETDATE()
    FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='meera.v'))
    AND ts.WeekStartDate='2026-05-26';

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='meera.v'))
    AND ts.WeekStartDate='2026-06-09'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'cypress-e2e', GETDATE()
    FROM TimesheetEntries te JOIN Timesheets ts ON ts.Id=te.TimesheetId
    WHERE ts.EmployeeId=(SELECT Id FROM Employees WHERE UserId=(SELECT Id FROM Users WHERE Username='meera.v'))
    AND ts.WeekStartDate='2026-06-09';
GO

PRINT 'Deepka team seed data inserted successfully.';
GO
