-- ================================================================
--  06_SeedDummyData.sql
--  Dummy seed data for all tables except Users (keep admin intact).
--  Safe to re-run — IF NOT EXISTS guards on every insert.
-- ================================================================
USE PRMToolDb;
GO

-- ================================================================
-- 1. EMPLOYEE PROFILES
--    ManagerId references Users.Id (not Employees.Id)
-- ================================================================

-- tarun.k (User 6) — Manager, no manager assigned
IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = 6)
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    VALUES (6, 'Tarun Khandelwal', 'Engineering', 'Bench', NULL, 1, GETDATE(), GETDATE());

-- Nirmal (User 3) — reports to priya.sharma (User 4)
IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = 3)
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    VALUES (3, 'Nirmal P', 'Engineering', 'Bench', 4, 1, GETDATE(), GETDATE());

-- ravi (User 5) — reports to priya.sharma (User 4)
IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = 5)
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    VALUES (5, 'Ravi Kumar', 'Engineering', 'Bench', 4, 1, GETDATE(), GETDATE());

-- sahil.k (User 7) — reports to tarun.k (User 6)
IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = 7)
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    VALUES (7, 'Sahil Khatri', 'QA', 'Bench', 6, 1, GETDATE(), GETDATE());

-- demo.user (User 8) — reports to tarun.k (User 6)
IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = 8)
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    VALUES (8, 'Demo User', 'DevOps', 'Bench', 6, 1, GETDATE(), GETDATE());

-- chinmay.j (User 9) — reports to priya.sharma (User 4)
IF NOT EXISTS (SELECT 1 FROM Employees WHERE UserId = 9)
    INSERT INTO Employees (UserId, FullName, Department, Status, ManagerId, IsActive, CreatedAt, UpdatedAt)
    VALUES (9, 'Chinmay Jian', 'Engineering', 'Bench', 4, 1, GETDATE(), GETDATE());
GO

-- ================================================================
-- 2. SKILLS  (no date columns on this table)
-- ================================================================
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'ASP.NET Core')
    INSERT INTO Skills (Name, Category) VALUES ('ASP.NET Core', 'Backend');
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'React')
    INSERT INTO Skills (Name, Category) VALUES ('React', 'Frontend');
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'SQL Server')
    INSERT INTO Skills (Name, Category) VALUES ('SQL Server', 'Backend');
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Docker')
    INSERT INTO Skills (Name, Category) VALUES ('Docker', 'DevOps');
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Selenium')
    INSERT INTO Skills (Name, Category) VALUES ('Selenium', 'QA');
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Python')
    INSERT INTO Skills (Name, Category) VALUES ('Python', 'Backend');
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Angular')
    INSERT INTO Skills (Name, Category) VALUES ('Angular', 'Frontend');
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Kubernetes')
    INSERT INTO Skills (Name, Category) VALUES ('Kubernetes', 'DevOps');
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Java')
    INSERT INTO Skills (Name, Category) VALUES ('Java', 'Backend');
IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Jest')
    INSERT INTO Skills (Name, Category) VALUES ('Jest', 'QA');
GO

-- ================================================================
-- 3. EMPLOYEE SKILLS  (no UpdatedAt on this table)
-- ================================================================

-- Priya Sharma (User 4): ASP.NET Core Advanced, SQL Server Advanced
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=4) AND SkillId = (SELECT Id FROM Skills WHERE Name='ASP.NET Core'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=4), (SELECT Id FROM Skills WHERE Name='ASP.NET Core'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=4) AND SkillId = (SELECT Id FROM Skills WHERE Name='SQL Server'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=4), (SELECT Id FROM Skills WHERE Name='SQL Server'), 'Advanced', GETDATE());

-- Tarun Khandelwal (User 6): Kubernetes Advanced, Docker Advanced, Python Intermediate
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=6) AND SkillId = (SELECT Id FROM Skills WHERE Name='Kubernetes'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=6), (SELECT Id FROM Skills WHERE Name='Kubernetes'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=6) AND SkillId = (SELECT Id FROM Skills WHERE Name='Docker'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=6), (SELECT Id FROM Skills WHERE Name='Docker'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=6) AND SkillId = (SELECT Id FROM Skills WHERE Name='Python'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=6), (SELECT Id FROM Skills WHERE Name='Python'), 'Intermediate', GETDATE());

-- Nirmal (User 3): ASP.NET Core Intermediate, SQL Server Beginner, React Beginner
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND SkillId = (SELECT Id FROM Skills WHERE Name='ASP.NET Core'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=3), (SELECT Id FROM Skills WHERE Name='ASP.NET Core'), 'Intermediate', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND SkillId = (SELECT Id FROM Skills WHERE Name='SQL Server'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=3), (SELECT Id FROM Skills WHERE Name='SQL Server'), 'Beginner', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND SkillId = (SELECT Id FROM Skills WHERE Name='React'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=3), (SELECT Id FROM Skills WHERE Name='React'), 'Beginner', GETDATE());

-- Ravi Kumar (User 5): React Advanced, Angular Intermediate, Jest Beginner
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND SkillId = (SELECT Id FROM Skills WHERE Name='React'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=5), (SELECT Id FROM Skills WHERE Name='React'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND SkillId = (SELECT Id FROM Skills WHERE Name='Angular'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=5), (SELECT Id FROM Skills WHERE Name='Angular'), 'Intermediate', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND SkillId = (SELECT Id FROM Skills WHERE Name='Jest'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=5), (SELECT Id FROM Skills WHERE Name='Jest'), 'Beginner', GETDATE());

-- Sahil Khatri (User 7): Selenium Advanced, Jest Intermediate, Python Beginner
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND SkillId = (SELECT Id FROM Skills WHERE Name='Selenium'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=7), (SELECT Id FROM Skills WHERE Name='Selenium'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND SkillId = (SELECT Id FROM Skills WHERE Name='Jest'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=7), (SELECT Id FROM Skills WHERE Name='Jest'), 'Intermediate', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND SkillId = (SELECT Id FROM Skills WHERE Name='Python'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=7), (SELECT Id FROM Skills WHERE Name='Python'), 'Beginner', GETDATE());

-- Demo User (User 8): Docker Advanced, Kubernetes Intermediate
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND SkillId = (SELECT Id FROM Skills WHERE Name='Docker'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=8), (SELECT Id FROM Skills WHERE Name='Docker'), 'Advanced', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND SkillId = (SELECT Id FROM Skills WHERE Name='Kubernetes'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=8), (SELECT Id FROM Skills WHERE Name='Kubernetes'), 'Intermediate', GETDATE());

-- Chinmay Jian (User 9): Java Intermediate, ASP.NET Core Beginner
IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND SkillId = (SELECT Id FROM Skills WHERE Name='Java'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=9), (SELECT Id FROM Skills WHERE Name='Java'), 'Intermediate', GETDATE());

IF NOT EXISTS (SELECT 1 FROM EmployeeSkills WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND SkillId = (SELECT Id FROM Skills WHERE Name='ASP.NET Core'))
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=9), (SELECT Id FROM Skills WHERE Name='ASP.NET Core'), 'Beginner', GETDATE());
GO

-- ================================================================
-- 4. PROJECTS  (2 more — Project 1 "Alpha Platform" already exists)
-- ================================================================
IF NOT EXISTS (SELECT 1 FROM Projects WHERE Name = 'InfraMonitor')
    INSERT INTO Projects (Name, Description, StartDate, EndDate, Status, ManagerId, TotalStoryPoints, Health, CreatedAt, UpdatedAt)
    VALUES ('InfraMonitor', 'Infrastructure monitoring and alerting platform', '2025-11-01', '2026-08-31',
            'Active', 6, 80, 'Attention', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Projects WHERE Name = 'RetailPOS v2')
    INSERT INTO Projects (Name, Description, StartDate, EndDate, Status, ManagerId, TotalStoryPoints, Health, CreatedAt, UpdatedAt)
    VALUES ('RetailPOS v2', 'Next-generation retail point-of-sale system', '2026-04-01', '2026-12-31',
            'Planned', 4, 120, 'OnTrack', GETDATE(), GETDATE());
GO

-- ================================================================
-- 5. MILESTONES  (3 per project)
--    Column is "Title" (not Name), "StoryPoints" (not StoryPointsAllocated)
-- ================================================================

-- Alpha Platform (Project Id = 1)
IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId = 1 AND Title = 'Project Kickoff')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES (1, 'Project Kickoff', '2025-07-31', 10, 'Done', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId = 1 AND Title = 'Core API Delivery')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES (1, 'Core API Delivery', '2025-10-31', 25, 'InProgress', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId = 1 AND Title = 'Production Release')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES (1, 'Production Release', '2025-12-31', 15, 'NotStarted', GETDATE(), GETDATE());

-- InfraMonitor
IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId = (SELECT Id FROM Projects WHERE Name='InfraMonitor') AND Title = 'Discovery & Design')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Projects WHERE Name='InfraMonitor'), 'Discovery & Design', '2025-12-31', 15, 'Done', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId = (SELECT Id FROM Projects WHERE Name='InfraMonitor') AND Title = 'Monitoring Agents')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Projects WHERE Name='InfraMonitor'), 'Monitoring Agents', '2026-03-31', 35, 'InProgress', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId = (SELECT Id FROM Projects WHERE Name='InfraMonitor') AND Title = 'Dashboard & Alerts')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Projects WHERE Name='InfraMonitor'), 'Dashboard & Alerts', '2026-08-31', 30, 'NotStarted', GETDATE(), GETDATE());

-- RetailPOS v2
IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId = (SELECT Id FROM Projects WHERE Name='RetailPOS v2') AND Title = 'Requirements Freeze')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 'Requirements Freeze', '2026-05-31', 20, 'Done', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId = (SELECT Id FROM Projects WHERE Name='RetailPOS v2') AND Title = 'MVP Build')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 'MVP Build', '2026-09-30', 60, 'NotStarted', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM Milestones WHERE ProjectId = (SELECT Id FROM Projects WHERE Name='RetailPOS v2') AND Title = 'UAT & Go-Live')
    INSERT INTO Milestones (ProjectId, Title, DueDate, StoryPoints, Status, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 'UAT & Go-Live', '2026-12-31', 40, 'NotStarted', GETDATE(), GETDATE());
GO

-- ================================================================
-- 6. ALLOCATIONS
--    Columns: EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive
--    ToDate is NOT NULL — use '2099-12-31' for open-ended active allocations
-- ================================================================

-- Nirmal (User 3) → Alpha Platform 70%
IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND ProjectId = 1)
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=3), 1, 70, '2025-09-01', '2099-12-31', 1, GETDATE(), GETDATE());

-- Nirmal (User 3) → RetailPOS v2 30%
IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND ProjectId = (SELECT Id FROM Projects WHERE Name='RetailPOS v2'))
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=3), (SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 30, '2026-04-15', '2099-12-31', 1, GETDATE(), GETDATE());

-- Ravi Kumar (User 5) → Alpha Platform 50%
IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND ProjectId = 1)
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=5), 1, 50, '2025-09-01', '2099-12-31', 1, GETDATE(), GETDATE());

-- Ravi Kumar (User 5) → RetailPOS v2 50%
IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND ProjectId = (SELECT Id FROM Projects WHERE Name='RetailPOS v2'))
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=5), (SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 50, '2026-04-15', '2099-12-31', 1, GETDATE(), GETDATE());

-- Sahil Khatri (User 7) → Alpha Platform 30%
IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND ProjectId = 1)
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=7), 1, 30, '2025-10-01', '2099-12-31', 1, GETDATE(), GETDATE());

-- Sahil Khatri (User 7) → InfraMonitor 30%
IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND ProjectId = (SELECT Id FROM Projects WHERE Name='InfraMonitor'))
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=7), (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 30, '2026-01-01', '2099-12-31', 1, GETDATE(), GETDATE());

-- Demo User (User 8) → InfraMonitor 100%
IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND ProjectId = (SELECT Id FROM Projects WHERE Name='InfraMonitor'))
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=8), (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 100, '2025-11-15', '2099-12-31', 1, GETDATE(), GETDATE());

-- Chinmay Jian (User 9) → InfraMonitor 50%
IF NOT EXISTS (SELECT 1 FROM Allocations WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND ProjectId = (SELECT Id FROM Projects WHERE Name='InfraMonitor'))
    INSERT INTO Allocations (EmployeeId, ProjectId, UtilisationPercent, FromDate, ToDate, IsActive, CreatedAt, UpdatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=9), (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 50, '2026-01-01', '2099-12-31', 1, GETDATE(), GETDATE());

-- Mark all allocated resources as Allocated
UPDATE Employees
SET    Status = 'Allocated', UpdatedAt = GETDATE()
WHERE  UserId IN (3, 5, 7, 8, 9);
GO

-- ================================================================
-- 7. TIMESHEETS  (3 past weeks: 2026-05-19, 2026-05-26, 2026-06-02)
--    No UpdatedAt column on Timesheets table
-- ================================================================

-- ---- Week 1: 2026-05-19 ----------------------------------------
IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate = '2026-05-19')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=3), '2026-05-19', 40.0, 'Submitted', '2026-05-23 17:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate = '2026-05-19')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=5), '2026-05-19', 38.0, 'Submitted', '2026-05-23 16:30', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND WeekStartDate = '2026-05-19')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=7), '2026-05-19', 32.0, 'Submitted', '2026-05-23 18:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND WeekStartDate = '2026-05-19')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=8), '2026-05-19', 45.0, 'Submitted', '2026-05-23 17:45', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND WeekStartDate = '2026-05-19')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=9), '2026-05-19', 0.0, 'Missed', NULL, GETDATE());

-- ---- Week 2: 2026-05-26 ----------------------------------------
IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate = '2026-05-26')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=3), '2026-05-26', 42.0, 'Submitted', '2026-05-30 16:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate = '2026-05-26')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=5), '2026-05-26', 40.0, 'Submitted', '2026-05-30 17:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND WeekStartDate = '2026-05-26')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=7), '2026-05-26', 0.0, 'Missed', NULL, GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND WeekStartDate = '2026-05-26')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=8), '2026-05-26', 44.0, 'Submitted', '2026-05-30 16:30', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND WeekStartDate = '2026-05-26')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=9), '2026-05-26', 36.0, 'Submitted', '2026-05-30 18:15', GETDATE());

-- ---- Week 3: 2026-06-02 ----------------------------------------
IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate = '2026-06-02')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=3), '2026-06-02', 38.5, 'Submitted', '2026-06-06 17:30', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate = '2026-06-02')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=5), '2026-06-02', 40.0, 'Submitted', '2026-06-06 16:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND WeekStartDate = '2026-06-02')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=7), '2026-06-02', 30.0, 'Submitted', '2026-06-06 17:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND WeekStartDate = '2026-06-02')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=8), '2026-06-02', 48.0, 'Submitted', '2026-06-06 18:00', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND WeekStartDate = '2026-06-02')
    INSERT INTO Timesheets (EmployeeId, WeekStartDate, TotalHours, Status, SubmittedAt, CreatedAt)
    VALUES ((SELECT Id FROM Employees WHERE UserId=9), '2026-06-02', 40.0, 'Submitted', '2026-06-06 17:45', GETDATE());
GO

-- ================================================================
-- 8. TIMESHEET ENTRIES  (no description column — just hours + project)
--    2 entries per submitted timesheet split by project
-- ================================================================

-- Helper macro: add entries for a given timesheet only if none exist yet
-- Nirmal: Alpha Platform 70% → ~28h, RetailPOS 30% → ~12h

-- Nirmal Week 1
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate='2026-05-19'))
BEGIN
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate='2026-05-19'),
        1, 28.0, GETDATE()
    );
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate='2026-05-19'),
        (SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 12.0, GETDATE()
    );
END

-- Nirmal Week 2
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate='2026-05-26'))
BEGIN
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate='2026-05-26'),
        1, 30.0, GETDATE()
    );
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate='2026-05-26'),
        (SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 12.0, GETDATE()
    );
END

-- Nirmal Week 3
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate='2026-06-02'))
BEGIN
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate='2026-06-02'),
        1, 27.0, GETDATE()
    );
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=3) AND WeekStartDate='2026-06-02'),
        (SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 11.5, GETDATE()
    );
END

-- Ravi: Alpha Platform 50% → ~19h, RetailPOS 50% → ~19h

-- Ravi Week 1
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate='2026-05-19'))
BEGIN
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate='2026-05-19'),
        1, 19.0, GETDATE()
    );
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate='2026-05-19'),
        (SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 19.0, GETDATE()
    );
END

-- Ravi Week 2
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate='2026-05-26'))
BEGIN
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate='2026-05-26'),
        1, 20.0, GETDATE()
    );
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate='2026-05-26'),
        (SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 20.0, GETDATE()
    );
END

-- Ravi Week 3
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate='2026-06-02'))
BEGIN
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate='2026-06-02'),
        1, 20.0, GETDATE()
    );
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=5) AND WeekStartDate='2026-06-02'),
        (SELECT Id FROM Projects WHERE Name='RetailPOS v2'), 20.0, GETDATE()
    );
END

-- Sahil: Alpha Platform 30% → ~10h, InfraMonitor 30% → ~10h, remainder on Alpha

-- Sahil Week 1
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=7) AND WeekStartDate='2026-05-19'))
BEGIN
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=7) AND WeekStartDate='2026-05-19'),
        1, 16.0, GETDATE()
    );
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=7) AND WeekStartDate='2026-05-19'),
        (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 16.0, GETDATE()
    );
END

-- Sahil Week 3 (Week 2 was Missed — no entries)
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=7) AND WeekStartDate='2026-06-02'))
BEGIN
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=7) AND WeekStartDate='2026-06-02'),
        1, 15.0, GETDATE()
    );
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=7) AND WeekStartDate='2026-06-02'),
        (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 15.0, GETDATE()
    );
END

-- Demo User: InfraMonitor 100%

-- Demo Week 1
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=8) AND WeekStartDate='2026-05-19'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=8) AND WeekStartDate='2026-05-19'),
        (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 45.0, GETDATE()
    );

-- Demo Week 2
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=8) AND WeekStartDate='2026-05-26'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=8) AND WeekStartDate='2026-05-26'),
        (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 44.0, GETDATE()
    );

-- Demo Week 3
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=8) AND WeekStartDate='2026-06-02'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=8) AND WeekStartDate='2026-06-02'),
        (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 48.0, GETDATE()
    );

-- Chinmay: InfraMonitor 50% (Week 1 Missed — skip)

-- Chinmay Week 2
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=9) AND WeekStartDate='2026-05-26'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=9) AND WeekStartDate='2026-05-26'),
        (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 36.0, GETDATE()
    );

-- Chinmay Week 3
IF NOT EXISTS (SELECT 1 FROM TimesheetEntries WHERE TimesheetId = (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=9) AND WeekStartDate='2026-06-02'))
    INSERT INTO TimesheetEntries (TimesheetId, ProjectId, HoursWorked, CreatedAt)
    VALUES (
        (SELECT Id FROM Timesheets WHERE EmployeeId=(SELECT Id FROM Employees WHERE UserId=9) AND WeekStartDate='2026-06-02'),
        (SELECT Id FROM Projects WHERE Name='InfraMonitor'), 40.0, GETDATE()
    );
GO

-- ================================================================
-- 9. ACTIVITY TAGS  (one tag per submitted timesheet entry)
-- ================================================================

-- Nirmal entries
IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND ts.WeekStartDate = '2026-05-19' AND te.ProjectId = 1))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'backend-dev', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND ts.WeekStartDate = '2026-05-19' AND te.ProjectId = 1;

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND ts.WeekStartDate = '2026-05-26' AND te.ProjectId = 1))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'api-development', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND ts.WeekStartDate = '2026-05-26' AND te.ProjectId = 1;

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND ts.WeekStartDate = '2026-06-02' AND te.ProjectId = 1))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'code-review', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=3) AND ts.WeekStartDate = '2026-06-02' AND te.ProjectId = 1;

-- Ravi entries
IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND ts.WeekStartDate = '2026-05-19' AND te.ProjectId = 1))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'frontend-dev', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND ts.WeekStartDate = '2026-05-19' AND te.ProjectId = 1;

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND ts.WeekStartDate = '2026-05-26' AND te.ProjectId = 1))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'ui-components', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND ts.WeekStartDate = '2026-05-26' AND te.ProjectId = 1;

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND ts.WeekStartDate = '2026-06-02' AND te.ProjectId = 1))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'react-integration', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=5) AND ts.WeekStartDate = '2026-06-02' AND te.ProjectId = 1;

-- Sahil entries
IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND ts.WeekStartDate = '2026-05-19' AND te.ProjectId = 1))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'test-automation', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=7) AND ts.WeekStartDate = '2026-05-19' AND te.ProjectId = 1;

-- Demo User entries (InfraMonitor)
IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND ts.WeekStartDate = '2026-05-19'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'devops-pipeline', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND ts.WeekStartDate = '2026-05-19';

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND ts.WeekStartDate = '2026-05-26'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'kubernetes-setup', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND ts.WeekStartDate = '2026-05-26';

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND ts.WeekStartDate = '2026-06-02'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'monitoring-alerts', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=8) AND ts.WeekStartDate = '2026-06-02';

-- Chinmay entries (InfraMonitor)
IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND ts.WeekStartDate = '2026-05-26'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'backend-services', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND ts.WeekStartDate = '2026-05-26';

IF NOT EXISTS (SELECT 1 FROM ActivityTags WHERE TimesheetEntryId IN (
    SELECT te.Id FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND ts.WeekStartDate = '2026-06-02'))
    INSERT INTO ActivityTags (TimesheetEntryId, TagName, CreatedAt)
    SELECT te.Id, 'api-integration', GETDATE()
    FROM TimesheetEntries te
    JOIN Timesheets ts ON ts.Id = te.TimesheetId
    WHERE ts.EmployeeId = (SELECT Id FROM Employees WHERE UserId=9) AND ts.WeekStartDate = '2026-06-02';
GO

PRINT 'Seed data inserted successfully.';
GO
