-- ============================================================
--  PRM TOOL — RBAC SCHEMA EXTENSION
--  Database  : PRMToolDb  (existing application database)
--
--  What this script adds to PRMToolDb:
--    1. Roles            — master table for the 3 system roles
--    2. Permissions      — atomic BRD-derived actions per module
--    3. RolePermissions  — M:N junction (which role gets what)
--    4. Resources        — person profile (alongside Employees)
--    5. Users.RoleId     — new FK column on the existing Users table
--
--  Safe to re-run — all CREATE statements are guarded with
--  IF NOT EXISTS / IF NOT EXISTS column checks.
--  Existing tables (Users, Employees, Projects, …) are NOT touched
--  except for the RoleId column addition.
-- ============================================================

USE PRMToolDb;
GO

-- ============================================================
--  1. ROLES
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.objects
               WHERE object_id = OBJECT_ID(N'Roles') AND type = 'U')
BEGIN
    CREATE TABLE Roles (
        Id          INT           PRIMARY KEY IDENTITY(1,1),
        Name        NVARCHAR(50)  NOT NULL UNIQUE,   -- Admin | Manager | Employee
        Description NVARCHAR(200) NULL,
        CreatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE()
    );
    PRINT 'Table Roles created.';
END
GO

-- ============================================================
--  2. PERMISSIONS
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.objects
               WHERE object_id = OBJECT_ID(N'Permissions') AND type = 'U')
BEGIN
    CREATE TABLE Permissions (
        Id          INT           PRIMARY KEY IDENTITY(1,1),
        Name        NVARCHAR(100) NOT NULL UNIQUE,   -- e.g. 'Projects.Read'
        Resource    NVARCHAR(50)  NOT NULL,           -- module name
        Action      NVARCHAR(20)  NOT NULL,           -- Create | Read | Update | Delete | Use
        Description NVARCHAR(200) NULL,
        CreatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE()
    );
    PRINT 'Table Permissions created.';
END
GO

-- ============================================================
--  3. ROLE-PERMISSIONS  (M:N junction)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.objects
               WHERE object_id = OBJECT_ID(N'RolePermissions') AND type = 'U')
BEGIN
    CREATE TABLE RolePermissions (
        RoleId       INT NOT NULL REFERENCES Roles(Id)       ON DELETE CASCADE,
        PermissionId INT NOT NULL REFERENCES Permissions(Id) ON DELETE CASCADE,
        PRIMARY KEY (RoleId, PermissionId)
    );
    PRINT 'Table RolePermissions created.';
END
GO

-- ============================================================
--  4. RESOURCES  (person profile — sits alongside Employees)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.objects
               WHERE object_id = OBJECT_ID(N'Resources') AND type = 'U')
BEGIN
    CREATE TABLE Resources (
        Id         INT           PRIMARY KEY IDENTITY(1,1),
        UserId     INT           NOT NULL UNIQUE REFERENCES Users(Id),
        FullName   NVARCHAR(100) NOT NULL,
        Department NVARCHAR(50)  NOT NULL,
        IsActive   BIT           NOT NULL DEFAULT 1,
        CreatedAt  DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt  DATETIME2     NOT NULL DEFAULT GETUTCDATE()
    );
    PRINT 'Table Resources created.';
END
GO

-- ============================================================
--  5. ADD RoleId COLUMN TO EXISTING Users TABLE
--     Nullable first so existing rows are not violated,
--     then populated from the existing Role string column.
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID(N'Users') AND name = 'RoleId')
BEGIN
    ALTER TABLE Users ADD RoleId INT NULL REFERENCES Roles(Id);
    PRINT 'Column Users.RoleId added.';
END
GO

-- ============================================================
--  SEED — ROLES  (skip if already seeded)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Roles WHERE Name = 'Admin')
BEGIN
    INSERT INTO Roles (Name, Description) VALUES
        ('Admin',    'System operator — full control over master data and configuration'),
        ('Manager',  'Delivery manager — allocates resources, monitors projects, uses AI'),
        ('Employee', 'Individual contributor — submits timesheets, views own allocations');
    PRINT 'Roles seeded.';
END
GO

-- ============================================================
--  POPULATE Users.RoleId from existing Users.Role string
-- ============================================================
UPDATE u
SET    u.RoleId = r.Id
FROM   Users u
       JOIN Roles r ON r.Name = u.Role
WHERE  u.RoleId IS NULL;
GO

-- ============================================================
--  SEED — PERMISSIONS  (BRD-aligned, all phases)
--  Skip if Permissions table already has rows.
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Permissions)
BEGIN
    INSERT INTO Permissions (Name, Resource, Action, Description) VALUES

    -- Phase 2: User Account Management (Admin only) ──────────
    ('Users.Create', 'Users', 'Create', 'Create a new user account'),
    ('Users.Read',   'Users', 'Read',   'View all user accounts'),
    ('Users.Update', 'Users', 'Update', 'Reset password or reactivate a user account'),
    ('Users.Delete', 'Users', 'Delete', 'Deactivate a user account'),

    -- Phase 3: Resource / Profile Management ─────────────────
    ('Resources.Create', 'Resources', 'Create', 'Create a new resource profile (Admin)'),
    ('Resources.Read',   'Resources', 'Read',   'View resource profiles (all roles, scoped at service layer)'),
    ('Resources.Update', 'Resources', 'Update', 'Update resource profile details (Admin)'),
    ('Resources.Delete', 'Resources', 'Delete', 'Deactivate a resource profile (Admin)'),

    -- Phase 3: Skill Management (Admin + Manager) ─────────────
    ('Skills.Create', 'Skills', 'Create', 'Add a skill to a resource profile'),
    ('Skills.Read',   'Skills', 'Read',   'View skills on a resource profile'),
    ('Skills.Update', 'Skills', 'Update', 'Update skill proficiency level'),
    ('Skills.Delete', 'Skills', 'Delete', 'Remove a skill from a resource profile'),

    -- Phase 4: Project Management ─────────────────────────────
    ('Projects.Create', 'Projects', 'Create', 'Create a new project (Admin only)'),
    ('Projects.Read',   'Projects', 'Read',   'View projects (Admin: all, Manager: own)'),
    ('Projects.Update', 'Projects', 'Update', 'Update project info or health status (Admin + Manager)'),
    ('Projects.Delete', 'Projects', 'Delete', 'Archive or close a project (Admin only)'),

    -- Phase 4: Milestone Management (Admin + Manager) ─────────
    ('Milestones.Create', 'Milestones', 'Create', 'Add a milestone to a project'),
    ('Milestones.Read',   'Milestones', 'Read',   'View milestones for a project'),
    ('Milestones.Update', 'Milestones', 'Update', 'Update milestone status or due date'),

    -- Phase 5: Resource Allocation (Admin + Manager) ──────────
    ('Allocations.Create', 'Allocations', 'Create', 'Allocate a resource to a project'),
    ('Allocations.Read',   'Allocations', 'Read',   'View allocations (Admin: all, Manager: own projects, Employee: own)'),
    ('Allocations.Delete', 'Allocations', 'Delete', 'End or remove an allocation'),

    -- Phase 6: Timesheet Management ───────────────────────────
    ('Timesheets.Create', 'Timesheets', 'Create', 'Submit a weekly timesheet (Employee only)'),
    ('Timesheets.Read',   'Timesheets', 'Read',   'View timesheets (Admin: all, Manager: team, Employee: own)'),

    -- Phase 9: System Configuration (Admin only) ──────────────
    ('SystemConfig.Read',   'SystemConfig', 'Read',   'View system configuration settings'),
    ('SystemConfig.Update', 'SystemConfig', 'Update', 'Update LLM provider, API key, scheduler interval, max hours'),

    -- AI Features (Manager only) ──────────────────────────────
    ('AI.Use', 'AI', 'Use', 'Use AI skill match and AI project risk summary');

    PRINT 'Permissions seeded.';
END
GO

-- ============================================================
--  SEED — ROLE-PERMISSION ASSIGNMENTS  (BRD rules)
--  Skip if RolePermissions already has rows.
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM RolePermissions)
BEGIN
    -- ADMIN: full access to everything
    INSERT INTO RolePermissions (RoleId, PermissionId)
    SELECT r.Id, p.Id
    FROM   Roles r CROSS JOIN Permissions p
    WHERE  r.Name = 'Admin';

    -- MANAGER: projects, resources, skills, allocations, timesheets, AI
    INSERT INTO RolePermissions (RoleId, PermissionId)
    SELECT r.Id, p.Id
    FROM   Roles r
           JOIN Permissions p ON p.Name IN (
               'Resources.Read',
               'Resources.Update',
               'Skills.Create', 'Skills.Read', 'Skills.Update', 'Skills.Delete',
               'Projects.Read', 'Projects.Update',
               'Milestones.Create', 'Milestones.Read', 'Milestones.Update',
               'Allocations.Create', 'Allocations.Read', 'Allocations.Delete',
               'Timesheets.Read',
               'AI.Use'
           )
    WHERE  r.Name = 'Manager';

    -- EMPLOYEE: view own data, submit timesheets
    INSERT INTO RolePermissions (RoleId, PermissionId)
    SELECT r.Id, p.Id
    FROM   Roles r
           JOIN Permissions p ON p.Name IN (
               'Resources.Read',
               'Allocations.Read',
               'Timesheets.Create',
               'Timesheets.Read'
           )
    WHERE  r.Name = 'Employee';

    PRINT 'RolePermissions seeded.';
END
GO

-- ============================================================
--  VERIFY — shows every role-permission assignment
-- ============================================================
SELECT  r.Name       AS [Role],
        p.Resource   AS [Resource],
        p.Action     AS [Action],
        p.Name       AS [Permission]
FROM    RolePermissions rp
        JOIN Roles      r ON r.Id = rp.RoleId
        JOIN Permissions p ON p.Id = rp.PermissionId
ORDER BY r.Name, p.Resource, p.Action;
