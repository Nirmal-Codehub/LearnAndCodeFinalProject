# UML Diagrams - PRM Tool

All diagrams use **Mermaid** syntax.

**How to view them:**
- In VS Code: open this file, press `Ctrl + Shift + V` for Markdown Preview. Install the *"Markdown Preview Mermaid Support"* extension if diagrams don't render.
- On GitHub: renders automatically in the browser.
- Online: paste any diagram block at [mermaid.live](https://mermaid.live)

---

## 1. Use Case Diagrams

### 1.1 System Overview - All Actors

This shows the three roles and their high-level responsibilities at a glance.

```mermaid
graph LR
    Admin(["👤 Admin"])
    Manager(["👤 Manager"])
    Employee(["👤 Employee"])

    subgraph PRM_System["PRM Tool System"]
        direction TB
        UC1["Manage User Accounts"]
        UC2["Manage Employee Profiles"]
        UC3["Manage Projects & Milestones"]
        UC4["View All Allocations"]
        UC5["System Configuration"]
        UC6["Resource Dashboard"]
        UC7["Allocate / End Allocation"]
        UC8["View My Projects & Health"]
        UC9["AI Skill Match"]
        UC10["AI Risk Summary"]
        UC11["View Team Timesheets"]
        UC12["Submit Weekly Timesheet"]
        UC13["View My Timesheets"]
        UC14["View My Allocations"]
        UC15["Login & Change Password"]
    end

    Admin --> UC1
    Admin --> UC2
    Admin --> UC3
    Admin --> UC4
    Admin --> UC5
    Admin --> UC15

    Manager --> UC6
    Manager --> UC7
    Manager --> UC8
    Manager --> UC9
    Manager --> UC10
    Manager --> UC11
    Manager --> UC15

    Employee --> UC12
    Employee --> UC13
    Employee --> UC14
    Employee --> UC15
```

---

### 1.2 Admin Use Cases

```mermaid
graph TD
    Admin(["👤 Admin"])

    subgraph UserMgmt["User Management"]
        A1["Create User Account"]
        A2["View All Users"]
        A3["Reset User Password"]
        A4["Deactivate User"]
        A5["Reactivate User"]
    end

    subgraph EmpMgmt["Employee Management"]
        B1["View All Employees"]
        B2["Update Employee Profile"]
        B3["Deactivate Employee"]
        B4["Assign Manager to Employee"]
        B5["Add / Update / Remove Skills"]
    end

    subgraph ProjMgmt["Project Management"]
        C1["Create Project"]
        C2["View All Projects"]
        C3["Update Project Details"]
        C4["Add Milestone"]
        C5["Update Milestone Status"]
    end

    subgraph AllocView["Allocation View"]
        D1["View All Allocations Company-wide"]
    end

    subgraph Config["System Config"]
        E1["Update LLM API Key"]
        E2["Switch AI Provider"]
        E3["Update Scheduler Interval"]
        E4["Update Max Weekly Hours"]
    end

    Admin --> UserMgmt
    Admin --> EmpMgmt
    Admin --> ProjMgmt
    Admin --> AllocView
    Admin --> Config

    A4 -.->|"also ends active allocations\nand blocks user login"| B3
```

---

### 1.3 Manager Use Cases

```mermaid
graph TD
    Manager(["👤 Manager"])

    subgraph Resources["Resource Management"]
        M1["View Resource Dashboard\n(Bench / Active employees)"]
        M2["Drill into Employee Details"]
        M3["Search Resources using AI"]
        M4["Allocate Employee to Project"]
        M5["End an Existing Allocation"]
    end

    subgraph Projects["My Projects"]
        M6["View My Projects with Health Status"]
        M7["View Milestones & Risk Flags"]
        M8["Get AI Risk Summary"]
    end

    subgraph Timesheets["Team Timesheets"]
        M9["View Team Timesheets by Week"]
        M10["See Missed Timesheet Flags"]
    end

    Manager --> Resources
    Manager --> Projects
    Manager --> Timesheets

    M3 -.->|"leads to"| M4
    M8 -.->|"reads data from"| M7
```

---

### 1.4 Employee Use Cases

```mermaid
graph TD
    Employee(["👤 Employee"])

    subgraph TS["Timesheets"]
        E1["Submit Weekly Timesheet"]
        E2["Log Hours per Project"]
        E3["Add Activity Tags per Entry"]
        E4["View Timesheet History"]
        E5["View Week Detail"]
    end

    subgraph Alloc["My Work"]
        E6["View My Active Allocations"]
    end

    subgraph Notif["Reminders"]
        E7["See Missed Timesheet Reminder\n(on menu if last week not submitted)"]
    end

    Employee --> E1
    Employee --> E4
    Employee --> E6
    Employee --> E7

    E1 --> E2
    E2 --> E3
    E4 --> E5
```

---

## 2. Class Diagrams

### 2.1 Domain Entities

I split this into two parts to keep it readable.

**Part A - User, Employee, Skills**

```mermaid
classDiagram
    class BaseEntity {
        +int Id
    }

    class User {
        +string Username
        +string Email
        +string FullName
        +string PasswordHash
        +UserRole Role
        +bool IsActive
        +bool ForcePasswordChange
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }

    class Employee {
        +int UserId
        +string FullName
        +string Department
        +EmployeeStatus Status
        +int? ManagerId
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }

    class Skill {
        +string Name
        +SkillCategory Category
    }

    class EmployeeSkill {
        +int EmployeeId
        +int SkillId
        +ProficiencyLevel ProficiencyLevel
        +DateTime CreatedAt
    }

    class SystemConfiguration {
        +string Key
        +string Value
        +DateTime UpdatedAt
        +int? UpdatedById
    }

    BaseEntity <|-- User
    BaseEntity <|-- Employee
    BaseEntity <|-- Skill
    BaseEntity <|-- EmployeeSkill
    BaseEntity <|-- SystemConfiguration

    User "1" --> "0..1" Employee : has profile
    Employee "N" --> "1" User : Manager (via ManagerId)
    Employee "1" --> "N" EmployeeSkill : has skills
    Skill "1" --> "N" EmployeeSkill : used in
```

---

**Part B - Projects, Allocations, Timesheets**

```mermaid
classDiagram
    class BaseEntity {
        +int Id
    }

    class Project {
        +string Name
        +string Description
        +DateOnly StartDate
        +DateOnly EndDate
        +ProjectStatus Status
        +int ManagerId
        +int TotalStoryPoints
        +ProjectHealth Health
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }

    class Milestone {
        +int ProjectId
        +string Title
        +DateOnly DueDate
        +int StoryPoints
        +MilestoneStatus Status
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }

    class Allocation {
        +int EmployeeId
        +int ProjectId
        +int UtilisationPercent
        +DateOnly FromDate
        +DateOnly ToDate
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }

    class Timesheet {
        +int EmployeeId
        +DateOnly WeekStartDate
        +decimal TotalHours
        +TimesheetStatus Status
        +DateTime? SubmittedAt
        +DateTime CreatedAt
    }

    class TimesheetEntry {
        +int TimesheetId
        +int ProjectId
        +decimal HoursWorked
        +DateTime CreatedAt
    }

    class ActivityTag {
        +int TimesheetEntryId
        +string TagName
        +DateTime CreatedAt
    }

    BaseEntity <|-- Project
    BaseEntity <|-- Milestone
    BaseEntity <|-- Allocation
    BaseEntity <|-- Timesheet
    BaseEntity <|-- TimesheetEntry
    BaseEntity <|-- ActivityTag

    Project "1" --> "N" Milestone : has
    Project "1" --> "N" Allocation : has
    Project "1" --> "N" TimesheetEntry : referenced in
    Allocation "N" --> "1" Project
    Timesheet "1" --> "N" TimesheetEntry : contains
    TimesheetEntry "1" --> "N" ActivityTag : tagged with
```

---

### 2.2 Repository Layer - Pattern Diagram

This shows how I used the Generic Repository pattern. `GenericRepository<T>` provides common CRUD, and each specific repo extends it with custom queries.

```mermaid
classDiagram
    class IGenericRepository~T~ {
        <<interface>>
        +GetByIdAsync(int id) Task~T~
        +GetAllAsync() Task~IEnumerable~T~~
        +AddAsync(T entity) Task~T~
        +UpdateAsync(T entity) Task
        +DeleteAsync(T entity) Task
        +SaveChangesAsync() Task~int~
    }

    class GenericRepository~T~ {
        #AppDbContext _context
        #DbSet~T~ _dbSet
        +GetByIdAsync(int id) Task~T~
        +GetAllAsync() Task~IEnumerable~T~~
        +AddAsync(T entity) Task~T~
        +UpdateAsync(T entity) Task
        +DeleteAsync(T entity) Task
        +SaveChangesAsync() Task~int~
    }

    class IUserRepository {
        <<interface>>
        +GetByUsernameAsync(string) Task~User~
        +IsUsernameUniqueAsync(string) Task~bool~
        +IsEmailUniqueAsync(string) Task~bool~
    }

    class IAllocationRepository {
        <<interface>>
        +GetActiveByEmployeeIdAsync(int) Task~IEnumerable~
        +GetTotalUtilisationInRangeAsync(int, DateOnly, DateOnly) Task~int~
        +HasActiveAllocationsAsync(int) Task~bool~
    }

    class ITimesheetRepository {
        <<interface>>
        +GetByEmployeeAndWeekAsync(int, DateOnly) Task~Timesheet~
        +GetTeamTimesheetsByWeekAsync(IEnumerable, DateOnly) Task~IEnumerable~
        +GetWithEntriesAsync(int) Task~Timesheet~
    }

    class UserRepository {
        +GetByUsernameAsync(string) Task~User~
        +IsUsernameUniqueAsync(string) Task~bool~
        +IsEmailUniqueAsync(string) Task~bool~
    }

    class AllocationRepository {
        +GetActiveByEmployeeIdAsync(int) Task~IEnumerable~
        +GetTotalUtilisationInRangeAsync(...) Task~int~
        +HasActiveAllocationsAsync(int) Task~bool~
    }

    IGenericRepository~T~ <|-- IUserRepository
    IGenericRepository~T~ <|-- IAllocationRepository
    IGenericRepository~T~ <|-- ITimesheetRepository

    GenericRepository~T~ ..|> IGenericRepository~T~

    UserRepository --|> GenericRepository~User~
    UserRepository ..|> IUserRepository

    AllocationRepository --|> GenericRepository~Allocation~
    AllocationRepository ..|> IAllocationRepository
```

---

### 2.3 Service Interface + AI Strategy Pattern

This shows the Strategy Pattern I used for the AI feature. The Manager uses `IAIService` and doesn't know or care whether Gemini or Groq is running behind it.

```mermaid
classDiagram
    class IAIService {
        <<interface>>
        +MatchResourcesAsync(requirement, candidates) Task~IEnumerable~SkillMatchResult~~
        +GenerateRiskSummaryAsync(context) Task~string~
    }

    class GeminiAIService {
        -HttpClient _httpClient
        -string _apiKey
        +MatchResourcesAsync(requirement, candidates) Task~IEnumerable~SkillMatchResult~~
        +GenerateRiskSummaryAsync(context) Task~string~
    }

    class GroqAIService {
        -HttpClient _httpClient
        -string _apiKey
        +MatchResourcesAsync(requirement, candidates) Task~IEnumerable~SkillMatchResult~~
        +GenerateRiskSummaryAsync(context) Task~string~
    }

    class AIServiceResolver {
        -ISystemConfigurationRepository _configRepo
        -IServiceProvider _serviceProvider
        +ResolveAsync() Task~IAIService~
    }

    class IAuthService {
        <<interface>>
        +LoginAsync(username, password) Task~AuthLoginResult~
        +ChangePasswordAsync(userId, newPassword) Task
    }

    class IAllocationService {
        <<interface>>
        +CreateAllocationAsync(request, managerId) Task~AllocationResult~
        +EndAllocationAsync(allocationId, managerId) Task
        +GetAllAllocationsAsync() Task~IEnumerable~
    }

    class ITimesheetService {
        <<interface>>
        +SubmitTimesheetAsync(employeeId, request) Task
        +GetEmployeeTimesheetHistoryAsync(employeeId) Task~IEnumerable~
        +MarkMissedTimesheetsAsync() Task
    }

    GeminiAIService ..|> IAIService
    GroqAIService ..|> IAIService
    AIServiceResolver --> IAIService : resolves to
```

---

## 3. Sequence Diagrams

### 3.1 Login Flow (with Forced Password Change)

```mermaid
sequenceDiagram
    actor User
    participant Console as ConsoleClient
    participant API as PRM.API
    participant Auth as AuthService
    participant Repo as UserRepository
    participant BCrypt as BCryptPasswordHasher
    participant JWT as JwtTokenService
    participant DB as SQL Server

    User->>Console: Enter username + password
    Console->>API: POST /api/auth/login
    API->>Auth: LoginAsync(username, password)
    Auth->>Repo: GetByUsernameAsync(username)
    Repo->>DB: SELECT * FROM Users WHERE Username = @u
    DB-->>Repo: User row
    Repo-->>Auth: User entity (or null)

    alt User not found or inactive
        Auth-->>API: throw BusinessRuleException
        API-->>Console: 400 { error: "Invalid credentials" }
        Console-->>User: Show error message
    else User found + active
        Auth->>BCrypt: Verify(password, user.PasswordHash)
        BCrypt-->>Auth: true / false

        alt Wrong password
            Auth-->>API: throw BusinessRuleException
            API-->>Console: 400 { error: "Invalid credentials" }
        else Correct password
            Auth->>JWT: GenerateToken(user)
            JWT-->>Auth: JWT string
            Auth-->>API: AuthLoginResult { Token, Role, ForcePasswordChange }
            API-->>Console: 200 { token, role, forcePasswordChange }
            Console->>Console: Store token in SessionManager

            alt forcePasswordChange = true
                Console-->>User: Show ChangePasswordScreen (blocks all other screens)
                User->>Console: Enter new password + confirm
                Console->>API: POST /api/auth/change-password (with JWT)
                API->>Auth: ChangePasswordAsync(userId, newPassword)
                Auth->>BCrypt: Hash(newPassword)
                BCrypt-->>Auth: new hash
                Auth->>DB: UPDATE Users SET PasswordHash, ForcePasswordChange = false
                DB-->>Auth: OK
                Auth-->>API: success
                API-->>Console: 200 OK
                Console-->>User: Show role-based main menu
            else forcePasswordChange = false
                Console-->>User: Show role-based main menu directly
            end
        end
    end
```

---

### 3.2 AI-Assisted Resource Allocation

This is one of the more complex flows. The key thing is - the AI never touches the DB. The app collects all the data first, then sends just a summary to the AI.

```mermaid
sequenceDiagram
    actor Manager
    participant Console as ConsoleClient
    participant API as PRM.API
    participant AllocSvc as AllocationService
    participant EmpSvc as EmployeeService
    participant AIResolver as AIServiceResolver
    participant AI as GeminiAIService (or Groq)
    participant ExternalAI as Gemini / Groq API
    participant DB as SQL Server

    Manager->>Console: Select "Find resource using AI"
    Console->>Manager: Ask for project + requirement text
    Manager->>Console: "I need a Java backend dev for 3 months"

    Console->>API: POST /api/ai/skill-match { projectId, requirement }
    API->>EmpSvc: GetTeamByManagerIdAsync(managerId)
    EmpSvc->>DB: SELECT employees WHERE ManagerId = @id + skills + allocations
    DB-->>EmpSvc: Employee list
    EmpSvc-->>API: Candidates (with skills, current utilisation, recent tags)

    Note over API: Filter out employees with 0% free capacity before calling AI

    API->>AIResolver: ResolveAsync()
    AIResolver->>DB: SELECT Value FROM SystemConfigurations WHERE Key = 'LLMProvider'
    DB-->>AIResolver: "Gemini"
    AIResolver-->>API: GeminiAIService instance

    API->>AI: MatchResourcesAsync(requirement, filteredCandidates)
    AI->>ExternalAI: HTTP POST with prompt + candidate context
    ExternalAI-->>AI: Ranked suggestions with reasons
    AI-->>API: List of SkillMatchResult

    API-->>Console: 200 { matches: [ {name, reason, suggestedPercent} ] }
    Console-->>Manager: Show AI results + disclaimer "AI-generated, verify before confirming"

    Manager->>Console: Select employee #1
    Console->>Manager: Ask utilisation %, from date, to date

    Console->>API: POST /api/allocations { employeeId, projectId, percent, from, to }
    API->>AllocSvc: CreateAllocationAsync(request, managerId)

    Note over AllocSvc: Validate: total utilisation in date range <= 100%
    AllocSvc->>DB: SUM(UtilisationPercent) WHERE EmployeeId = @id AND dates overlap
    DB-->>AllocSvc: current total (e.g. 50%)

    alt 50% + new 50% = 100% - OK
        AllocSvc->>DB: INSERT INTO Allocations
        AllocSvc->>DB: UPDATE Employees SET Status = 'Allocated'
        DB-->>AllocSvc: OK
        AllocSvc-->>API: AllocationResult
        API-->>Console: 200 OK
        Console-->>Manager: "Allocation saved ✓"
    else Would exceed 100%
        AllocSvc-->>API: throw AllocationConflictException
        API-->>Console: 409 { error: "Would exceed 100%. Current: 50%, Requested: 60%" }
        Console-->>Manager: Show error
    end
```

---

### 3.3 Timesheet Submission

```mermaid
sequenceDiagram
    actor Employee
    participant Console as ConsoleClient
    participant API as PRM.API
    participant TSSvc as TimesheetService
    participant AllocRepo as AllocationRepository
    participant ConfigRepo as SystemConfigRepo
    participant DB as SQL Server

    Employee->>Console: Select "Submit Timesheet"
    Console->>Employee: Ask for week start date (default: last Monday)
    Employee->>Console: Enter date (e.g. 02-06-2026)

    Console->>API: GET /api/allocations/my?week=2026-06-02
    API->>DB: Get active allocations for this employee in that week
    DB-->>API: [ { project: Alpha Portal, 50% }, { project: Beta CRM, 50% } ]
    API-->>Console: Active projects for the week

    loop For each project
        Console->>Employee: Show project name + allocation % + expected hours
        Employee->>Console: Enter hours worked (e.g. 18)
        Employee->>Console: Select activity tags (e.g. 2, 4)
    end

    Console->>Employee: Show summary + total hours
    Employee->>Console: Confirm [S]

    Console->>API: POST /api/timesheets { weekStart, entries: [{projectId, hours, tags}] }
    API->>TSSvc: SubmitTimesheetAsync(employeeId, request)

    TSSvc->>DB: Check if Timesheet already exists for this employee + week
    DB-->>TSSvc: null (not submitted yet)

    TSSvc->>ConfigRepo: GetValueAsync("MaxWeeklyHours")
    ConfigRepo-->>TSSvc: "40"

    loop For each entry
        TSSvc->>AllocRepo: GetAllocation(employeeId, projectId, week)
        AllocRepo-->>TSSvc: Allocation (50%)
        TSSvc->>TSSvc: Validate: 18 hrs <= 50% * 40 = 20 hrs ✓
    end

    TSSvc->>TSSvc: Validate: total 18+20=38 hrs <= 40 hrs ✓
    TSSvc->>TSSvc: Validate: week is not in the future ✓

    TSSvc->>DB: INSERT Timesheet (status = Submitted)
    TSSvc->>DB: INSERT TimesheetEntries x2
    TSSvc->>DB: INSERT ActivityTags for each entry
    DB-->>TSSvc: OK

    TSSvc-->>API: success
    API-->>Console: 200 OK
    Console-->>Employee: "Timesheet submitted ✓"
```

---

### 3.4 Background Scheduler - Project Health Check

```mermaid
sequenceDiagram
    participant Scheduler as ProjectHealthScheduler (IHostedService)
    participant ConfigRepo as SystemConfigRepo
    participant ProjectRepo as ProjectRepository
    participant MilestoneRepo as MilestoneRepository
    participant TSRepo as TimesheetRepository
    participant AllocRepo as AllocationRepository
    participant DB as SQL Server

    Note over Scheduler: Triggered every N hours (from SystemConfigurations)

    Scheduler->>ConfigRepo: GetValueAsync("SchedulerInterval")
    ConfigRepo-->>Scheduler: "4" (hours)

    Scheduler->>ProjectRepo: GetActiveAndPlannedAsync()
    ProjectRepo->>DB: SELECT projects WHERE Status IN ('Active','Planned')
    DB-->>ProjectRepo: Project list
    ProjectRepo-->>Scheduler: Projects

    loop For each project
        Scheduler->>MilestoneRepo: GetByProjectIdAsync(projectId)
        MilestoneRepo-->>Scheduler: Milestones

        Note over Scheduler: Check for overdue milestones (DueDate < today AND Status != Done)

        Scheduler->>AllocRepo: GetActiveByProjectIdAsync(projectId)
        AllocRepo-->>Scheduler: Active allocations (employee + %)

        Scheduler->>ConfigRepo: GetValueAsync("MaxWeeklyHours")
        ConfigRepo-->>Scheduler: "40"

        loop For each allocated employee
            Scheduler->>TSRepo: GetByEmployeeAndWeekAsync(employeeId, lastWeek)
            TSRepo-->>Scheduler: Timesheet (or null if missed)
            Note over Scheduler: Expected hours = allocation% * 40
            Note over Scheduler: Actual hours = timesheet total (or 0 if missed)
        end

        alt Any milestone overdue OR any employee logged < 50% expected
            Scheduler->>DB: UPDATE Projects SET Health = 'AtRisk' WHERE Id = @id
        else Any milestone due within 7 days OR any employee < 75% expected
            Scheduler->>DB: UPDATE Projects SET Health = 'Attention' WHERE Id = @id
        else All OK
            Scheduler->>DB: UPDATE Projects SET Health = 'OnTrack' WHERE Id = @id
        end
    end

    Note over Scheduler: Now check for missed timesheets

    Scheduler->>AllocRepo: GetAllActiveAsync()
    AllocRepo-->>Scheduler: All active employees

    loop For each active employee
        Scheduler->>TSRepo: GetByEmployeeAndWeekAsync(employeeId, lastCompletedWeek)
        TSRepo-->>Scheduler: Timesheet or null

        alt No timesheet for last week
            Scheduler->>DB: INSERT Timesheet (status = 'Missed', totalHours = 0)
        end
    end
```

---

### 3.5 AI Risk Summary

```mermaid
sequenceDiagram
    actor Manager
    participant Console as ConsoleClient
    participant API as PRM.API
    participant ProjSvc as ProjectService
    participant AIResolver as AIServiceResolver
    participant AI as IAIService (Gemini or Groq)
    participant DB as SQL Server

    Manager->>Console: View project → Press [A] for AI Risk Summary
    Console->>API: POST /api/ai/risk-summary/201

    API->>ProjSvc: GetProjectDetailAsync(201)
    ProjSvc->>DB: SELECT project + milestones + allocations
    DB-->>ProjSvc: Full project data
    ProjSvc-->>API: ProjectDetail

    API->>DB: SELECT last 2 weeks timesheet entries for allocated employees
    DB-->>API: Timesheet data

    Note over API: Build ProjectRiskContext:\n- milestone titles, due dates, status, overdue flag\n- for each allocated employee: expected hours vs logged hours

    API->>AIResolver: ResolveAsync()
    AIResolver->>DB: SELECT LLMProvider from SystemConfigurations
    DB-->>AIResolver: "Gemini"
    AIResolver-->>API: GeminiAIService

    API->>AI: GenerateRiskSummaryAsync(riskContext)
    Note over AI: Formats a prompt with project facts\nAsks AI for a plain-English paragraph

    AI-->>API: "The Backend API milestone is at risk..."

    API-->>Console: 200 { summary: "The Backend API milestone..." }
    Console-->>Manager: Show AI paragraph + note "AI-generated from milestone and timesheet data"
```

---

## 4. Entity Relationship Diagram

The full ER diagram for all 11 tables.

```mermaid
erDiagram
    Users {
        int Id PK
        nvarchar Username UK
        nvarchar Email UK
        nvarchar FullName
        nvarchar PasswordHash
        nvarchar Role
        bit IsActive
        bit ForcePasswordChange
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Employees {
        int Id PK
        int UserId FK
        nvarchar FullName
        nvarchar Department
        nvarchar Status
        int ManagerId FK
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Skills {
        int Id PK
        nvarchar Name
        nvarchar Category
    }

    EmployeeSkills {
        int Id PK
        int EmployeeId FK
        int SkillId FK
        nvarchar ProficiencyLevel
        datetime2 CreatedAt
    }

    Projects {
        int Id PK
        nvarchar Name
        nvarchar Description
        date StartDate
        date EndDate
        nvarchar Status
        int ManagerId FK
        int TotalStoryPoints
        nvarchar Health
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Milestones {
        int Id PK
        int ProjectId FK
        nvarchar Title
        date DueDate
        int StoryPoints
        nvarchar Status
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Allocations {
        int Id PK
        int EmployeeId FK
        int ProjectId FK
        int UtilisationPercent
        date FromDate
        date ToDate
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Timesheets {
        int Id PK
        int EmployeeId FK
        date WeekStartDate
        decimal TotalHours
        nvarchar Status
        datetime2 SubmittedAt
        datetime2 CreatedAt
    }

    TimesheetEntries {
        int Id PK
        int TimesheetId FK
        int ProjectId FK
        decimal HoursWorked
        datetime2 CreatedAt
    }

    ActivityTags {
        int Id PK
        int TimesheetEntryId FK
        nvarchar TagName
        datetime2 CreatedAt
    }

    SystemConfigurations {
        int Id PK
        nvarchar Key UK
        nvarchar Value
        datetime2 UpdatedAt
        int UpdatedById FK
    }

    Users ||--o| Employees : "has employee profile"
    Users ||--o{ Projects : "manages (ManagerId)"
    Users }o--o{ Employees : "is manager of (ManagerId on Employee)"
    Employees ||--o{ EmployeeSkills : "has"
    Skills ||--o{ EmployeeSkills : "assigned to"
    Projects ||--o{ Milestones : "has"
    Projects ||--o{ Allocations : "has"
    Employees ||--o{ Allocations : "allocated in"
    Employees ||--o{ Timesheets : "submits"
    Timesheets ||--o{ TimesheetEntries : "contains"
    Projects ||--o{ TimesheetEntries : "referenced in"
    TimesheetEntries ||--o{ ActivityTags : "tagged with"
    Users ||--o{ SystemConfigurations : "last updated by"
```
