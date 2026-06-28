-- ============================================================
-- PRM Tool - Step 2: Create All Tables
-- Run this script connected to PRMToolDb
-- ============================================================

USE PRMToolDb;
GO

-- ============================================================
-- Users
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id]                  INT            NOT NULL IDENTITY(1,1),
        [Username]            NVARCHAR(100)  NOT NULL,
        [Email]               NVARCHAR(255)  NOT NULL,
        [FullName]            NVARCHAR(200)  NOT NULL,
        [PasswordHash]        NVARCHAR(500)  NOT NULL,
        [Role]                NVARCHAR(20)   NOT NULL,    -- Admin | Manager | Employee
        [IsActive]            BIT            NOT NULL DEFAULT 1,
        [ForcePasswordChange] BIT            NOT NULL DEFAULT 1,
        [CreatedAt]           DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt]           DATETIME2      NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [UQ_Users_Username] UNIQUE ([Username]),
        CONSTRAINT [UQ_Users_Email]    UNIQUE ([Email]),
        CONSTRAINT [CK_Users_Role] CHECK ([Role] IN ('Admin','Manager','Employee'))
    );
    PRINT 'Table Users created.';
END
GO

-- ============================================================
-- Employees
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Employees]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Employees] (
        [Id]         INT            NOT NULL IDENTITY(1,1),
        [UserId]     INT            NOT NULL,
        [FullName]   NVARCHAR(200)  NOT NULL,
        [Department] NVARCHAR(100)  NOT NULL,
        [Status]     NVARCHAR(20)   NOT NULL DEFAULT 'Bench',   -- Bench | Allocated
        [ManagerId]  INT            NULL,                        -- FK to Users.Id
        [IsActive]   BIT            NOT NULL DEFAULT 1,
        [CreatedAt]  DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt]  DATETIME2      NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT [PK_Employees]           PRIMARY KEY ([Id]),
        CONSTRAINT [UQ_Employees_UserId]    UNIQUE ([UserId]),
        CONSTRAINT [FK_Employees_Users]     FOREIGN KEY ([UserId])    REFERENCES [dbo].[Users]([Id]),
        CONSTRAINT [FK_Employees_Manager]   FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[Users]([Id]),
        CONSTRAINT [CK_Employees_Status]    CHECK ([Status] IN ('Bench','Allocated'))
    );

    CREATE INDEX [IX_Employees_Status]    ON [dbo].[Employees]([Status]);
    CREATE INDEX [IX_Employees_ManagerId] ON [dbo].[Employees]([ManagerId]);
    PRINT 'Table Employees created.';
END
GO

-- ============================================================
-- Skills
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Skills]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Skills] (
        [Id]       INT           NOT NULL IDENTITY(1,1),
        [Name]     NVARCHAR(100) NOT NULL,
        [Category] NVARCHAR(50)  NOT NULL,   -- Backend | Frontend | DevOps | QA | Other

        CONSTRAINT [PK_Skills]              PRIMARY KEY ([Id]),
        CONSTRAINT [UQ_Skills_Name_Cat]     UNIQUE ([Name], [Category]),
        CONSTRAINT [CK_Skills_Category]     CHECK ([Category] IN ('Backend','Frontend','DevOps','QA','Other'))
    );
    PRINT 'Table Skills created.';
END
GO

-- ============================================================
-- EmployeeSkills
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EmployeeSkills]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[EmployeeSkills] (
        [Id]               INT          NOT NULL IDENTITY(1,1),
        [EmployeeId]       INT          NOT NULL,
        [SkillId]          INT          NOT NULL,
        [ProficiencyLevel] NVARCHAR(20) NOT NULL,   -- Beginner | Intermediate | Advanced
        [CreatedAt]        DATETIME2    NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT [PK_EmployeeSkills]            PRIMARY KEY ([Id]),
        CONSTRAINT [UQ_EmployeeSkills_Emp_Skill]  UNIQUE ([EmployeeId], [SkillId]),
        CONSTRAINT [FK_EmployeeSkills_Employee]   FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeSkills_Skill]      FOREIGN KEY ([SkillId])    REFERENCES [dbo].[Skills]([Id])    ON DELETE CASCADE,
        CONSTRAINT [CK_EmployeeSkills_Level]      CHECK ([ProficiencyLevel] IN ('Beginner','Intermediate','Advanced'))
    );

    CREATE INDEX [IX_EmployeeSkills_EmployeeId] ON [dbo].[EmployeeSkills]([EmployeeId]);
    PRINT 'Table EmployeeSkills created.';
END
GO

-- ============================================================
-- Projects
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Projects]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Projects] (
        [Id]               INT            NOT NULL IDENTITY(1,1),
        [Name]             NVARCHAR(200)  NOT NULL,
        [Description]      NVARCHAR(1000) NULL,
        [StartDate]        DATE           NOT NULL,
        [EndDate]          DATE           NOT NULL,
        [Status]           NVARCHAR(20)   NOT NULL DEFAULT 'Planned',  -- Planned | Active | OnHold | Completed
        [ManagerId]        INT            NOT NULL,
        [TotalStoryPoints] INT            NOT NULL DEFAULT 0,
        [Health]           NVARCHAR(20)   NOT NULL DEFAULT 'OnTrack',  -- OnTrack | Attention | AtRisk
        [CreatedAt]        DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt]        DATETIME2      NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT [PK_Projects]          PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Projects_Manager]  FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[Users]([Id]),
        CONSTRAINT [CK_Projects_Status]   CHECK ([Status]  IN ('Planned','Active','OnHold','Completed')),
        CONSTRAINT [CK_Projects_Health]   CHECK ([Health]  IN ('OnTrack','Attention','AtRisk')),
        CONSTRAINT [CK_Projects_Dates]    CHECK ([EndDate] > [StartDate])
    );

    CREATE INDEX [IX_Projects_ManagerId] ON [dbo].[Projects]([ManagerId]);
    CREATE INDEX [IX_Projects_Status]    ON [dbo].[Projects]([Status]);
    PRINT 'Table Projects created.';
END
GO

-- ============================================================
-- Milestones
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Milestones]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Milestones] (
        [Id]          INT           NOT NULL IDENTITY(1,1),
        [ProjectId]   INT           NOT NULL,
        [Title]       NVARCHAR(200) NOT NULL,
        [DueDate]     DATE          NOT NULL,
        [StoryPoints] INT           NOT NULL DEFAULT 0,
        [Status]      NVARCHAR(20)  NOT NULL DEFAULT 'NotStarted',  -- NotStarted | InProgress | Done
        [CreatedAt]   DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt]   DATETIME2     NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT [PK_Milestones]          PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Milestones_Project]  FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Projects]([Id]) ON DELETE CASCADE,
        CONSTRAINT [CK_Milestones_Status]   CHECK ([Status] IN ('NotStarted','InProgress','Done'))
    );

    CREATE INDEX [IX_Milestones_ProjectId] ON [dbo].[Milestones]([ProjectId]);
    CREATE INDEX [IX_Milestones_DueDate]   ON [dbo].[Milestones]([DueDate]);
    PRINT 'Table Milestones created.';
END
GO

-- ============================================================
-- Allocations
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Allocations]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Allocations] (
        [Id]                 INT       NOT NULL IDENTITY(1,1),
        [EmployeeId]         INT       NOT NULL,
        [ProjectId]          INT       NOT NULL,
        [UtilisationPercent] INT       NOT NULL,
        [FromDate]           DATE      NOT NULL,
        [ToDate]             DATE      NOT NULL,
        [IsActive]           BIT       NOT NULL DEFAULT 1,
        [CreatedAt]          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt]          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT [PK_Allocations]          PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Allocations_Employee] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([Id]),
        CONSTRAINT [FK_Allocations_Project]  FOREIGN KEY ([ProjectId])  REFERENCES [dbo].[Projects]([Id]),
        CONSTRAINT [CK_Allocations_Percent]  CHECK ([UtilisationPercent] BETWEEN 1 AND 100),
        CONSTRAINT [CK_Allocations_Dates]    CHECK ([ToDate] > [FromDate])
    );

    CREATE INDEX [IX_Allocations_EmployeeId]        ON [dbo].[Allocations]([EmployeeId]);
    CREATE INDEX [IX_Allocations_ProjectId]         ON [dbo].[Allocations]([ProjectId]);
    CREATE INDEX [IX_Allocations_IsActive_EmpId]    ON [dbo].[Allocations]([IsActive], [EmployeeId]);
    PRINT 'Table Allocations created.';
END
GO

-- ============================================================
-- Timesheets
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Timesheets]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Timesheets] (
        [Id]            INT           NOT NULL IDENTITY(1,1),
        [EmployeeId]    INT           NOT NULL,
        [WeekStartDate] DATE          NOT NULL,
        [TotalHours]    DECIMAL(5,2)  NOT NULL DEFAULT 0,
        [Status]        NVARCHAR(20)  NOT NULL,              -- Submitted | Missed
        [SubmittedAt]   DATETIME2     NULL,
        [CreatedAt]     DATETIME2     NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT [PK_Timesheets]           PRIMARY KEY ([Id]),
        CONSTRAINT [UQ_Timesheets_Emp_Week]  UNIQUE ([EmployeeId], [WeekStartDate]),
        CONSTRAINT [FK_Timesheets_Employee]  FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([Id]),
        CONSTRAINT [CK_Timesheets_Status]    CHECK ([Status] IN ('Submitted','Missed'))
    );

    CREATE INDEX [IX_Timesheets_EmployeeId]    ON [dbo].[Timesheets]([EmployeeId]);
    CREATE INDEX [IX_Timesheets_WeekStartDate] ON [dbo].[Timesheets]([WeekStartDate]);
    PRINT 'Table Timesheets created.';
END
GO

-- ============================================================
-- TimesheetEntries
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TimesheetEntries]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[TimesheetEntries] (
        [Id]          INT          NOT NULL IDENTITY(1,1),
        [TimesheetId] INT          NOT NULL,
        [ProjectId]   INT          NOT NULL,
        [HoursWorked] DECIMAL(5,2) NOT NULL,
        [CreatedAt]   DATETIME2    NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT [PK_TimesheetEntries]          PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TimesheetEntries_Sheet]    FOREIGN KEY ([TimesheetId]) REFERENCES [dbo].[Timesheets]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_TimesheetEntries_Project]  FOREIGN KEY ([ProjectId])   REFERENCES [dbo].[Projects]([Id]),
        CONSTRAINT [CK_TimesheetEntries_Hours]    CHECK ([HoursWorked] >= 0)
    );

    CREATE INDEX [IX_TimesheetEntries_TimesheetId] ON [dbo].[TimesheetEntries]([TimesheetId]);
    CREATE INDEX [IX_TimesheetEntries_ProjectId]   ON [dbo].[TimesheetEntries]([ProjectId]);
    PRINT 'Table TimesheetEntries created.';
END
GO

-- ============================================================
-- ActivityTags
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ActivityTags]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[ActivityTags] (
        [Id]               INT           NOT NULL IDENTITY(1,1),
        [TimesheetEntryId] INT           NOT NULL,
        [TagName]          NVARCHAR(100) NOT NULL,
        [CreatedAt]        DATETIME2     NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT [PK_ActivityTags]              PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ActivityTags_Entry]        FOREIGN KEY ([TimesheetEntryId])
            REFERENCES [dbo].[TimesheetEntries]([Id]) ON DELETE CASCADE
    );

    CREATE INDEX [IX_ActivityTags_EntryId] ON [dbo].[ActivityTags]([TimesheetEntryId]);
    PRINT 'Table ActivityTags created.';
END
GO

-- ============================================================
-- SystemConfigurations
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SystemConfigurations]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[SystemConfigurations] (
        [Id]          INT            NOT NULL IDENTITY(1,1),
        [Key]         NVARCHAR(100)  NOT NULL,
        [Value]       NVARCHAR(1000) NOT NULL,
        [UpdatedAt]   DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedById] INT            NULL,

        CONSTRAINT [PK_SystemConfigurations]        PRIMARY KEY ([Id]),
        CONSTRAINT [UQ_SystemConfigurations_Key]    UNIQUE ([Key]),
        CONSTRAINT [FK_SystemConfigurations_User]   FOREIGN KEY ([UpdatedById])
            REFERENCES [dbo].[Users]([Id]) ON DELETE SET NULL
    );
    PRINT 'Table SystemConfigurations created.';
END
GO

PRINT '========================================';
PRINT 'All tables created successfully.';
PRINT '========================================';
