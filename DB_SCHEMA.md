# Database Schema Design - PRM Tool

This document explains every design decision I made for the database. I want to be able to come back to this later and understand why things are the way they are.

---

## Quick Overview

**Database:** SQL Server  
**ORM:** Entity Framework Core  
**Total Tables:** 11  

```
Users
Employees
Skills
EmployeeSkills
Projects
Milestones
Allocations
Timesheets
TimesheetEntries
ActivityTags
SystemConfigurations
```

---

## Design Decisions I Made Early On

### 1. Why I separated Users and Employees

At first I thought I'd just have one `Users` table and put everything in it. But then I realized:

- Not every user IS an employee. The `Admin` role is a system user but doesn't need an allocation, skills, or timesheets.
- An Employee has a professional profile (department, skills, allocation history) that's completely separate from login credentials.
- If I put everything in one table, I'd end up with a LOT of nullable columns.

So the split is:
- `Users` = login account (username, password, role, active/inactive)
- `Employees` = professional profile (department, skills, allocations, timesheets)

They're linked 1:1 via `UserId` on the `Employees` table. Every employee has exactly one user account, but an Admin user doesn't have an employee row.

### 2. Why I used `DateOnly` for dates and `DateTime`/`DateTime2` for timestamps

Fields like `StartDate`, `EndDate`, `WeekStartDate`, `FromDate`, `ToDate`, and `DueDate` are **calendar dates** with no time component. Using `datetime2` for these would be misleading and could cause timezone bugs. So I use `DATE` in SQL Server and `DateOnly` in C#.

Fields like `CreatedAt`, `UpdatedAt`, `SubmittedAt` are actual **moments in time**, so they use `DATETIME2` in SQL and `DateTime` in C#.

### 3. Why I stored enums as strings, not integers

In EF Core I could store enums as integers (0, 1, 2...) but I chose strings (`'Active'`, `'Bench'`, `'OnTrack'` etc.). The reason:

- If I look at the database directly, I can understand what's in there without decoding numbers
- If I add or reorder enum values later, integer values could shift and corrupt existing data
- Check constraints (like `Role IN ('Admin','Manager','Employee')`) are easier to read and enforce

The tiny storage overhead is not worth worrying about for this application.

### 4. Soft deletes everywhere

Nothing is ever hard-deleted from this database. Instead:
- Users have `IsActive` (false = deactivated, can't log in)
- Employees have `IsActive` (false = deactivated)
- Allocations have `IsActive` (false = ended)

Why? Because the BRD says "All historical data is preserved." If a manager ended an allocation, that allocation should still show in history. If an employee is deactivated, their past timesheets and allocations still exist for reporting.

---

## Tables - Full Detail

---

### Table: `Users`

**Purpose:** Stores login credentials and role for every person who can access the system.

```sql
CREATE TABLE Users (
    Id                   INT            NOT NULL IDENTITY(1,1),
    Username             NVARCHAR(100)  NOT NULL,
    Email                NVARCHAR(255)  NOT NULL,
    FullName             NVARCHAR(200)  NOT NULL,
    PasswordHash         NVARCHAR(500)  NOT NULL,
    Role                 NVARCHAR(20)   NOT NULL,
    IsActive             BIT            NOT NULL DEFAULT 1,
    ForcePasswordChange  BIT            NOT NULL DEFAULT 1,
    CreatedAt            DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt            DATETIME2      NOT NULL DEFAULT GETUTCDATE()
)
```

| Column | Type | Notes |
|--------|------|-------|
| Id | INT IDENTITY | Auto-incrementing PK |
| Username | NVARCHAR(100) | Unique login name |
| Email | NVARCHAR(255) | Unique, used for communication |
| FullName | NVARCHAR(200) | Display name shown in UI |
| PasswordHash | NVARCHAR(500) | BCrypt hash, never plain text. BCrypt hashes are ~60 chars but 500 is safe buffer |
| Role | NVARCHAR(20) | `Admin`, `Manager`, or `Employee` - enforced by check constraint |
| IsActive | BIT | `1` = can log in, `0` = blocked |
| ForcePasswordChange | BIT | `1` = must change password on next login. Set by Admin when creating accounts |
| CreatedAt / UpdatedAt | DATETIME2 | Audit columns, always UTC |

**Constraints:**
- `PK_Users` - primary key on `Id`
- `UQ_Users_Username` - unique constraint on `Username`
- `UQ_Users_Email` - unique constraint on `Email`
- `CK_Users_Role` - check constraint: `Role IN ('Admin','Manager','Employee')`

**Indexes:**
- The unique constraints on Username and Email automatically create indexes. These are queried on every login.

**Why `PasswordHash` is NVARCHAR(500):**  
BCrypt hashes are always exactly 60 characters, but I made it 500 to be safe in case I ever switch hashing algorithms. Never store plain text passwords - the hash is what goes in here.

---

### Table: `Employees`

**Purpose:** Professional profile for each employee. Linked 1:1 to a `Users` row.

```sql
CREATE TABLE Employees (
    Id          INT            NOT NULL IDENTITY(1,1),
    UserId      INT            NOT NULL,   -- FK to Users
    FullName    NVARCHAR(200)  NOT NULL,
    Department  NVARCHAR(100)  NOT NULL,
    Status      NVARCHAR(20)   NOT NULL DEFAULT 'Bench',
    ManagerId   INT            NULL,       -- FK to Users (Manager-role user)
    IsActive    BIT            NOT NULL DEFAULT 1,
    CreatedAt   DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2      NOT NULL DEFAULT GETUTCDATE()
)
```

| Column | Notes |
|--------|-------|
| UserId | One-to-one with Users. Every employee must have a user account |
| Department | E.g. "Backend", "Frontend", "DevOps", "QA" |
| Status | `Bench` (available) or `Allocated` (on at least one active project). **This is computed and updated by the application**, not manually set |
| ManagerId | Points to a `Users.Id` where Role = `Manager`. Optional - an employee might not have a manager assigned yet |
| IsActive | When an employee is deactivated by Admin, this becomes false |

**Constraints:**
- `UQ_Employees_UserId` - ensures 1:1 link with Users
- `FK_Employees_Users` - foreign key to Users (no cascade - if user deleted, reject)
- `FK_Employees_Manager` - FK to Users for the manager link (nullable)
- `CK_Employees_Status` - check: `Status IN ('Bench','Allocated')`

**Indexes:**
- `IX_Employees_Status` - the Resource Dashboard filters by status frequently
- `IX_Employees_ManagerId` - Managers query their own team by ManagerId

**Important design note on ManagerId:**  
I thought about putting ManagerId on the `Users` table, but it makes more sense here on `Employees` because:
1. Only employees have a manager relationship
2. The manager assignment is a professional/org-chart concept, not a login concept

---

### Table: `Skills`

**Purpose:** A lookup table of available skills. Think of it as a master list.

```sql
CREATE TABLE Skills (
    Id       INT           NOT NULL IDENTITY(1,1),
    Name     NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50)  NOT NULL
)
```

| Column | Notes |
|--------|-------|
| Name | E.g. "Java", "React", "Docker" |
| Category | `Backend`, `Frontend`, `DevOps`, `QA`, or `Other` |

**Constraints:**
- `UQ_Skills_Name_Cat` - unique on (Name, Category) - can't have the same skill twice in the same category

**Design note:**  
I could have embedded skills directly on the Employee (as a comma-separated string or JSON). But that would make it very hard to search by skill. Having a proper `Skills` table means I can query "give me all employees who have Java (Advanced)" efficiently.

---

### Table: `EmployeeSkills`

**Purpose:** Join table connecting Employees and Skills. Stores the proficiency level too.

```sql
CREATE TABLE EmployeeSkills (
    Id               INT          NOT NULL IDENTITY(1,1),
    EmployeeId       INT          NOT NULL,
    SkillId          INT          NOT NULL,
    ProficiencyLevel NVARCHAR(20) NOT NULL,
    CreatedAt        DATETIME2    NOT NULL DEFAULT GETUTCDATE()
)
```

| Column | Notes |
|--------|-------|
| EmployeeId | FK to Employees |
| SkillId | FK to Skills |
| ProficiencyLevel | `Beginner`, `Intermediate`, or `Advanced` |

**Constraints:**
- `UQ_EmployeeSkills_Emp_Skill` - an employee can't have the same skill listed twice
- `FK_EmployeeSkills_Employee` - cascades on delete (if employee deleted, remove their skills too)
- `FK_EmployeeSkills_Skill` - cascades on delete
- `CK_EmployeeSkills_Level` - check: valid proficiency values only

**Why a separate table and not just a text field:**  
By having this as proper relational data, the AI skill matching logic can pull structured data. Instead of parsing text, it can do: "get all employees where they have skill X with level Intermediate or above."

---

### Table: `Projects`

**Purpose:** All projects managed by the company.

```sql
CREATE TABLE Projects (
    Id               INT            NOT NULL IDENTITY(1,1),
    Name             NVARCHAR(200)  NOT NULL,
    Description      NVARCHAR(1000) NULL,
    StartDate        DATE           NOT NULL,
    EndDate          DATE           NOT NULL,
    Status           NVARCHAR(20)   NOT NULL DEFAULT 'Planned',
    ManagerId        INT            NOT NULL,
    TotalStoryPoints INT            NOT NULL DEFAULT 0,
    Health           NVARCHAR(20)   NOT NULL DEFAULT 'OnTrack',
    CreatedAt        DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt        DATETIME2      NOT NULL DEFAULT GETUTCDATE()
)
```

| Column | Notes |
|--------|-------|
| Status | `Planned`, `Active`, `OnHold`, or `Completed` |
| ManagerId | FK to Users (must be a Manager-role user). The manager who owns this project |
| TotalStoryPoints | Sum of all milestone story points |
| Health | `OnTrack`, `Attention`, or `AtRisk`. **Updated by the background scheduler**, not manually set |

**Constraints:**
- `FK_Projects_Manager` - FK to Users (no cascade - don't delete project if manager is removed)
- `CK_Projects_Status` - check constraint on Status values
- `CK_Projects_Health` - check constraint on Health values
- `CK_Projects_Dates` - check: `EndDate > StartDate`

**Indexes:**
- `IX_Projects_ManagerId` - Managers query their own projects
- `IX_Projects_Status` - Scheduler queries active/planned projects

**Why I store `Health` in the DB:**  
The scheduler updates this column every N hours. The console just reads it. This avoids having to compute health on every read, which would be slow if there were many projects.

---

### Table: `Milestones`

**Purpose:** Key deliverables / checkpoints for a project.

```sql
CREATE TABLE Milestones (
    Id          INT           NOT NULL IDENTITY(1,1),
    ProjectId   INT           NOT NULL,
    Title       NVARCHAR(200) NOT NULL,
    DueDate     DATE          NOT NULL,
    StoryPoints INT           NOT NULL DEFAULT 0,
    Status      NVARCHAR(20)  NOT NULL DEFAULT 'NotStarted',
    CreatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE()
)
```

| Column | Notes |
|--------|-------|
| DueDate | DATE type - no time component needed |
| StoryPoints | How many story points this milestone is worth (used for progress tracking) |
| Status | `NotStarted`, `InProgress`, or `Done` |

**Constraints:**
- `FK_Milestones_Project` - cascades on delete (delete project = delete its milestones)
- `CK_Milestones_Status` - valid status values

**Indexes:**
- `IX_Milestones_ProjectId` - always loaded with a project
- `IX_Milestones_DueDate` - scheduler queries for overdue milestones

**How overdue is calculated:**  
In the scheduler: `DueDate < TODAY AND Status != 'Done'`. This is a simple check but it's effective.

---

### Table: `Allocations`

**Purpose:** Tracks which employee is working on which project, for what percentage of their time, and for how long.

This is the most important table in the system. Most of the business logic revolves around it.

```sql
CREATE TABLE Allocations (
    Id                  INT       NOT NULL IDENTITY(1,1),
    EmployeeId          INT       NOT NULL,
    ProjectId           INT       NOT NULL,
    UtilisationPercent  INT       NOT NULL,
    FromDate            DATE      NOT NULL,
    ToDate              DATE      NOT NULL,
    IsActive            BIT       NOT NULL DEFAULT 1,
    CreatedAt           DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt           DATETIME2 NOT NULL DEFAULT GETUTCDATE()
)
```

| Column | Notes |
|--------|-------|
| UtilisationPercent | 1-100. E.g. 50 means the employee works 50% of their time on this project |
| FromDate / ToDate | DATE type - the duration of the allocation |
| IsActive | `1` = current allocation, `0` = ended. We never delete allocations for history |

**Constraints:**
- `CK_Allocations_Percent` - `UtilisationPercent BETWEEN 1 AND 100`
- `CK_Allocations_Dates` - `ToDate > FromDate`
- `FK_Allocations_Employee` - FK to Employees (no cascade - protect history)
- `FK_Allocations_Project` - FK to Projects (no cascade)

**Indexes:**
- `IX_Allocations_EmployeeId` - used when checking what an employee is allocated to
- `IX_Allocations_ProjectId` - used when viewing who is on a project
- `IX_Allocations_IsActive_EmpId` - composite index for the utilisation check query (runs on every new allocation)

**The most important business rule - the 100% cap:**

This cannot be enforced by a simple DB constraint because it's a SUM across multiple rows. It has to be checked in `AllocationService`:

```
When adding a new allocation:
  SUM(UtilisationPercent)
  WHERE EmployeeId = @emp
    AND IsActive = 1
    AND FromDate <= @newToDate     -- overlaps
    AND ToDate >= @newFromDate     -- overlaps
  + @newUtilisationPercent
  must be <= 100
```

If this check fails, I throw `AllocationConflictException` which maps to HTTP 409.

**Why `IsActive` instead of deleting:**  
When a manager ends an allocation early, we don't delete the row. We set `IsActive = false` and update `ToDate` to today. This way the allocation history is preserved. The employee's status (Bench/Allocated) is then recomputed: if they have NO active allocations left, they become Bench.

---

### Table: `Timesheets`

**Purpose:** One row per employee per week. Tracks whether they submitted or missed.

```sql
CREATE TABLE Timesheets (
    Id            INT          NOT NULL IDENTITY(1,1),
    EmployeeId    INT          NOT NULL,
    WeekStartDate DATE         NOT NULL,
    TotalHours    DECIMAL(5,2) NOT NULL DEFAULT 0,
    Status        NVARCHAR(20) NOT NULL,
    SubmittedAt   DATETIME2    NULL,
    CreatedAt     DATETIME2    NOT NULL DEFAULT GETUTCDATE()
)
```

| Column | Notes |
|--------|-------|
| WeekStartDate | Always a Monday. The console defaults to last Monday when the employee submits. |
| TotalHours | Sum of all entry hours. `DECIMAL(5,2)` allows values like `38.50` |
| Status | `Submitted` (employee did it) or `Missed` (scheduler created this row with 0 hours after the week passed) |
| SubmittedAt | Timestamp when submitted. NULL for MISSED rows |

**Constraints:**
- `UQ_Timesheets_Emp_Week` - unique on (EmployeeId, WeekStartDate). One timesheet per week per person.
- `FK_Timesheets_Employee` - FK to Employees
- `CK_Timesheets_Status` - valid status values

**Indexes:**
- `IX_Timesheets_EmployeeId` - employee views their own history
- `IX_Timesheets_WeekStartDate` - manager filters by week, scheduler uses this too

**How MISSED timesheets are created:**  
The background scheduler runs and checks: for each active employee, for the most recent completed week (last Monday to last Sunday), does a Timesheet row exist? If not, it inserts one with `Status = 'Missed'` and `TotalHours = 0`. This is what makes the "MISSED ⚠" flag appear.

**Why I don't just check absence:**  
It would be simpler to say "if there's no row, they missed it." But having an actual MISSED row makes queries much simpler - managers can just JOIN timesheets and see the status directly, no need for complex left-join logic.

---

### Table: `TimesheetEntries`

**Purpose:** One row per project within a timesheet. Breaks down how many hours were spent on each project.

```sql
CREATE TABLE TimesheetEntries (
    Id          INT          NOT NULL IDENTITY(1,1),
    TimesheetId INT          NOT NULL,
    ProjectId   INT          NOT NULL,
    HoursWorked DECIMAL(5,2) NOT NULL,
    CreatedAt   DATETIME2    NOT NULL DEFAULT GETUTCDATE()
)
```

**Validation enforced in application (not DB):**
```
HoursWorked per entry <= (AllocationPercent / 100) * MaxWeeklyHours
```
Example: if allocated 50% and max weekly hours is 40, max hours for that project = 20.

**Constraints:**
- `FK_TimesheetEntries_Sheet` - FK to Timesheets, CASCADE on delete (delete timesheet = delete entries)
- `FK_TimesheetEntries_Project` - FK to Projects (no cascade)
- `CK_TimesheetEntries_Hours` - `HoursWorked >= 0`

---

### Table: `ActivityTags`

**Purpose:** Tags describing what kind of work was done in a timesheet entry. This is the data that powers the AI skill matching over time.

```sql
CREATE TABLE ActivityTags (
    Id               INT           NOT NULL IDENTITY(1,1),
    TimesheetEntryId INT           NOT NULL,
    TagName          NVARCHAR(100) NOT NULL,
    CreatedAt        DATETIME2     NOT NULL DEFAULT GETUTCDATE()
)
```

**Examples of tag values:**
- "Backend API Development"
- "Microservices / Architecture"
- "WebSocket / Real-time Features"
- "Bug Fixing"
- "Code Review / Mentoring"

These tags are shown to the AI when doing skill matching. If an employee recently worked on "Microservices" for 3 weeks, the AI knows they have recent hands-on experience - more valuable than just a static profile skill.

**Constraints:**
- `FK_ActivityTags_Entry` - FK to TimesheetEntries, CASCADE on delete

**Design decision - no enum, just text:**  
I store tag names as free text strings. The console shows a fixed list to pick from, but storing the actual string means:
1. I can search and group by tag name easily
2. The "Other" option allows custom text
3. If I add new tags to the list later, old data is still valid

---

### Table: `SystemConfigurations`

**Purpose:** Key-value store for app settings that can be changed by Admin at runtime.

```sql
CREATE TABLE SystemConfigurations (
    Id          INT            NOT NULL IDENTITY(1,1),
    Key         NVARCHAR(100)  NOT NULL,
    Value       NVARCHAR(1000) NOT NULL,
    UpdatedAt   DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    UpdatedById INT            NULL
)
```

**Seed data (these rows are always inserted on first run):**

| Key | Default Value | Purpose |
|-----|---------------|---------|
| LLMProvider | Gemini | Which AI provider to use |
| LLMApiKey | (empty) | The API key - set by Admin |
| SchedulerInterval | 4 | How often scheduler runs, in hours |
| MaxWeeklyHours | 40 | Used in timesheet validation |

**Constraints:**
- `UQ_SystemConfigurations_Key` - each setting key is unique
- `FK_SystemConfigurations_User` - nullable FK to Users (tracks who last changed each setting)

**Why not use appsettings.json for these:**  
If I put the LLM API key in appsettings.json, changing it means redeploying. Having it in the database means Admin can update it from the console without touching any files or restarting the server (well, except the scheduler interval - that one needs a restart to take effect, which is a known limitation).

---

## Relationships Summary

| Relationship | Type | How |
|-------------|------|-----|
| User ↔ Employee | 1:0..1 (one-to-zero-or-one) | `Employees.UserId` = `Users.Id` (UNIQUE FK) |
| User → Projects | 1:N (one manager has many projects) | `Projects.ManagerId` = `Users.Id` |
| User → Employee (Manager) | 1:N (one manager has many employees) | `Employees.ManagerId` = `Users.Id` |
| Employee ↔ Skills | M:N (many-to-many) | Via `EmployeeSkills` join table |
| Project → Milestones | 1:N | `Milestones.ProjectId` |
| Employee → Allocations | 1:N | `Allocations.EmployeeId` |
| Project → Allocations | 1:N | `Allocations.ProjectId` |
| Employee → Timesheets | 1:N | `Timesheets.EmployeeId` |
| Timesheet → TimesheetEntries | 1:N | `TimesheetEntries.TimesheetId` |
| Project → TimesheetEntries | 1:N | `TimesheetEntries.ProjectId` |
| TimesheetEntry → ActivityTags | 1:N | `ActivityTags.TimesheetEntryId` |
| User → SystemConfigurations | 1:N (optional audit) | `SystemConfigurations.UpdatedById` |

---

## All Indexes Explained

| Index | Table | Column(s) | Why |
|-------|-------|-----------|-----|
| PK (auto) | All tables | Id | Primary key lookup |
| UQ_Users_Username | Users | Username | Login query: `WHERE Username = @u` |
| UQ_Users_Email | Users | Email | Uniqueness check on create |
| UQ_Employees_UserId | Employees | UserId | Ensure 1:1 with Users |
| IX_Employees_Status | Employees | Status | Resource Dashboard: `WHERE Status = 'Bench'` |
| IX_Employees_ManagerId | Employees | ManagerId | Manager sees their own team |
| UQ_Skills_Name_Cat | Skills | (Name, Category) | Prevent duplicate skill entries |
| IX_EmployeeSkills_EmployeeId | EmployeeSkills | EmployeeId | Load skills for one employee |
| IX_Projects_ManagerId | Projects | ManagerId | Manager's project list |
| IX_Projects_Status | Projects | Status | Scheduler: `WHERE Status IN ('Active','Planned')` |
| IX_Milestones_ProjectId | Milestones | ProjectId | Load milestones for a project |
| IX_Milestones_DueDate | Milestones | DueDate | Scheduler: `WHERE DueDate < TODAY AND Status != 'Done'` |
| IX_Allocations_EmployeeId | Allocations | EmployeeId | Get what an employee is allocated to |
| IX_Allocations_ProjectId | Allocations | ProjectId | Get who is on a project |
| IX_Allocations_IsActive_EmpId | Allocations | (IsActive, EmployeeId) | The 100% cap check - runs on every allocation |
| UQ_Timesheets_Emp_Week | Timesheets | (EmployeeId, WeekStartDate) | Prevent double submission |
| IX_Timesheets_EmployeeId | Timesheets | EmployeeId | Employee's own history |
| IX_Timesheets_WeekStartDate | Timesheets | WeekStartDate | Manager filters by week |
| IX_TimesheetEntries_TimesheetId | TimesheetEntries | TimesheetId | Load entries for a timesheet |
| IX_ActivityTags_EntryId | ActivityTags | TimesheetEntryId | Load tags for an entry |
| UQ_SystemConfigurations_Key | SystemConfigurations | Key | Setting lookup by key name |

---

## Business Rules: DB vs Application

Some rules are enforced at the database level (constraints). Others have to be done in application code because they involve multiple rows or complex logic.

### Enforced at the DB level (constraints)

| Rule | How |
|------|-----|
| Username must be unique | `UNIQUE` constraint on `Users.Username` |
| Email must be unique | `UNIQUE` constraint on `Users.Email` |
| Role must be valid | `CHECK` constraint: `Role IN ('Admin','Manager','Employee')` |
| UtilisationPercent 1-100 | `CHECK` constraint on `Allocations` |
| FromDate < ToDate | `CHECK` constraint on `Allocations` |
| One timesheet per week | `UNIQUE` constraint on `(EmployeeId, WeekStartDate)` |
| HoursWorked >= 0 | `CHECK` constraint on `TimesheetEntries` |
| Status values must be valid | `CHECK` constraints on all status columns |

### Enforced at the Application level (in service classes)

| Rule | Where | Why it can't be in DB |
|------|-------|----------------------|
| Sum of utilisation for overlapping allocations <= 100% | `AllocationService.CreateAllocationAsync` | Requires SUM across multiple rows - no single-row constraint can do this |
| Hours per project <= allocation% × max_weekly_hours | `TimesheetService.SubmitAsync` | Requires joining Allocations + SystemConfig - can't be a simple check constraint |
| Total hours <= MaxWeeklyHours | `TimesheetService.SubmitAsync` | MaxWeeklyHours comes from SystemConfigurations table |
| Can't submit timesheet for future week | `TimesheetService.SubmitAsync` | Involves comparing to today's date at runtime |
| Can only log hours for allocated projects | `TimesheetService.SubmitAsync` | Requires checking Allocations table for that week |
| Only project owner Manager can end allocations | `AllocationService.EndAllocationAsync` | Requires checking Projects.ManagerId = requesting manager |
| Manager can only see/allocate their own team | Multiple services | Requires checking Employees.ManagerId = logged-in manager |
| Deactivating employee ends all active allocations | `EmployeeService.DeactivateAsync` | Multi-step operation: update employee + update allocations + recompute status |
| Password must be 8+ chars, 1 uppercase, 1 number | `ChangePasswordRequestValidator` | Validation rule on input |

---

## EF Core to SQL Mapping

Here's how EF Core maps the C# types to SQL Server types:

| C# Type | SQL Server Type | Notes |
|---------|----------------|-------|
| `int` | `INT` | |
| `string` | `NVARCHAR(n)` | Length set in `IEntityTypeConfiguration` |
| `bool` | `BIT` | |
| `DateTime` | `DATETIME2` | |
| `DateOnly` | `DATE` | |
| `decimal` | `DECIMAL(5,2)` | Precision set explicitly in config |
| `enum` (stored as string) | `NVARCHAR(20)` | Using `.HasConversion<string>()` in config |

I set all the string lengths and decimal precision explicitly in the EF Core configuration files (`Persistence/Configurations/*.cs`) rather than letting EF use defaults. This gives me control and makes the generated SQL match what I designed.

---

## How to Set Up the Database

1. Open SQL Server Management Studio (or VS Code with SQL extension)
2. Run `database/01_CreateDatabase.sql` connected to `master`
3. Run `database/02_CreateTables.sql` connected to `PRMToolDb`
4. Run `database/03_SeedData.sql` connected to `PRMToolDb`

Or: just run the API and let `DatabaseSeeder.cs` handle the seed data automatically on startup (it uses `IF NOT EXISTS` checks so it's safe to run multiple times).

The `DatabaseSeeder` doesn't create tables - it only inserts the admin user and system config defaults if they don't already exist. So you still need to run the SQL scripts first.

---

## What I'd Do Differently With More Time

1. **Migrations** - I should have used EF Core migrations (`dotnet ef migrations add`) instead of writing manual SQL scripts. Migrations are better because they track schema changes over time and can be rolled back. I went with manual scripts for now because it's easier to understand what's happening when you're learning.

2. **More indexes** - Once the app has real data I'd profile slow queries and add indexes based on actual usage patterns, not just guesses.

3. **Audit tables** - For a production system I'd add proper audit logging (who changed what, when). Right now I only have `UpdatedAt` timestamps.
