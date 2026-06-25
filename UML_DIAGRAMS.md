# UML Diagrams — Project & Resource Management (PRM) Tool

**How to view Mermaid diagrams:**
- VS Code: `Ctrl + Shift + V` (install *Markdown Preview Mermaid Support* extension)
- GitHub: renders automatically
- Online: [mermaid.live](https://mermaid.live)

---

## 1. System Overview

The PRM Tool is a console-based client-server application for IT services companies. It replaces manual spreadsheet-driven resource planning with a system that tracks employees, projects, allocations, and timesheets — and uses an LLM to intelligently match people to projects and surface project risks in plain English.

**Architecture:** Clean Architecture with 5 projects
- `PRM.Domain` — entities, enums, exceptions, repository interfaces
- `PRM.Application` — service interfaces, business logic, DTOs
- `PRM.Infrastructure` — EF Core, JWT, BCrypt, AI services, scheduler
- `PRM.API` — ASP.NET Core Web API, controllers, middleware
- `PRM.ConsoleClient` — console UI, HTTP client, screens

**Data flow:** Console Client → HTTP → REST API → Application Services → Domain/Infrastructure → SQL Server

---

## 2. Actors Identification

| Actor | Type | Description |
|---|---|---|
| **Admin** | Primary | System operator. Manages master data (users, employees, projects, config). Does not run projects day-to-day. |
| **Manager** | Primary | Delivery manager. Allocates resources, monitors project health, uses AI features. |
| **Employee** | Primary | Individual contributor. Submits weekly timesheets, views own allocations. |
| **Background Scheduler** | Secondary (automated) | `ProjectHealthScheduler` — runs on a configured interval. Recalculates project health and marks missed timesheets. No human triggers it. |
| **AI Provider** | External System | Google Gemini or Groq (Llama 3). Receives structured context from the application and returns ranked suggestions or risk summaries. |

---

## 3. Detailed Use Cases

### UC-01: Login

| Field | Detail |
|---|---|
| **Actor** | Admin, Manager, Employee |
| **Description** | User authenticates with username and password. On success, receives a JWT token and is directed to their role-specific menu. |
| **Preconditions** | API is running. User account exists and `IsActive = true`. |
| **Main Flow** | 1. User enters username and password. 2. API validates credentials against BCrypt hash. 3. If `ForcePasswordChange = true`, redirect to Change Password screen. 4. Else, issue JWT token and navigate to role menu. |
| **Alternate Flow** | Wrong password or inactive account → show error, return to login. |
| **Postconditions** | JWT token stored in `SessionManager`. User accesses their menu. |

---

### UC-02: Force Password Change

| Field | Detail |
|---|---|
| **Actor** | Admin, Manager, Employee (any new account) |
| **Description** | Mandatory on first login for every Admin-created account. User sets a personal password before accessing any feature. |
| **Preconditions** | Login successful. `ForcePasswordChange = true` on the user record. |
| **Main Flow** | 1. New Password screen shown — cannot be skipped. 2. User enters and confirms new password. 3. Server validates (8+ chars, 1 uppercase, 1 number). 4. Password hash updated, `ForcePasswordChange = false`. |
| **Alternate Flow** | Passwords do not match → error, re-prompt. Weak password → error, re-prompt. |
| **Postconditions** | Password updated. `ForcePasswordChange = false`. User lands on their menu. |

---

### UC-03: Create User Account

| Field | Detail |
|---|---|
| **Actor** | Admin |
| **Description** | Admin creates a login account for any role. Only way new users enter the system — no self-registration. |
| **Preconditions** | Admin is logged in. |
| **Main Flow** | 1. Admin enters Full Name, Email, Username, Temporary Password, Role (Admin/Manager/Employee). 2. Server checks uniqueness of username and email. 3. Password hashed. User record created with `ForcePasswordChange = true`. 4. User ID displayed in success message. |
| **Alternate Flow** | Duplicate username or email → server error shown, Admin re-enters details. |
| **Postconditions** | User record created. User can log in and will be forced to change password. |

---

### UC-04: Allocate Resource to Project

| Field | Detail |
|---|---|
| **Actor** | Manager |
| **Description** | Manager assigns an employee from their team to a project with a utilisation % and date range. Can be AI-assisted or direct. |
| **Preconditions** | Manager logged in. At least one project exists. At least one employee in Manager's team with free capacity. |
| **Main Flow** | 1. Manager selects project. 2. (Optional) Types a natural-language requirement → AI returns ranked candidates. 3. Selects employee. 4. Enters utilisation %, from date, to date. 5. Server validates total utilisation for overlapping period ≤ 100%. 6. Allocation record created. Employee status updated to Allocated. |
| **Alternate Flow A** | Total utilisation would exceed 100% → 409 Conflict error, allocation rejected. |
| **Alternate Flow B** | Project not Active/Planned → allocation rejected. |
| **Alternate Flow C** | From date ≥ To date → validation error. |
| **Postconditions** | Allocation record created (`IsActive = true`). Employee `Status = Allocated`. |

---

### UC-05: Submit Timesheet

| Field | Detail |
|---|---|
| **Actor** | Employee |
| **Description** | Employee logs hours worked per project for a specific week, along with activity tags describing the type of work. |
| **Preconditions** | Employee logged in with at least one active allocation. Week is not in the future. No timesheet exists for that week. |
| **Main Flow** | 1. Employee selects week (defaults to last Monday). 2. System loads active allocations for that week. 3. For each project, Employee enters hours and selects activity tags. 4. Server validates: hours per project ≤ allocation% × MaxWeeklyHours, total ≤ MaxWeeklyHours. 5. Timesheet + TimesheetEntries + ActivityTags created. Status = Submitted. |
| **Alternate Flow A** | Hours exceed project cap → validation error shown per project. |
| **Alternate Flow B** | Total hours exceed MaxWeeklyHours → validation error. |
| **Alternate Flow C** | Future week date entered → error "cannot submit for a future week". |
| **Alternate Flow D** | Timesheet already exists for that week → error "already submitted". |
| **Postconditions** | Timesheet record created (Status = Submitted). Employee reminder disappears from menu. Activity tags stored for AI matching. |

---

### UC-06: AI Skill Match

| Field | Detail |
|---|---|
| **Actor** | Manager, AI Provider (Gemini/Groq) |
| **Description** | Manager describes a staffing need in plain English. System queries the DB for available team members, sends structured context to AI, returns a ranked list with reasons. |
| **Preconditions** | Manager logged in. AI API key configured. Manager has at least one team member with free capacity. |
| **Main Flow** | 1. Manager types requirement (minimum 10 chars, free-form English). 2. Application loads Manager's team employees with skills, capacity %, and recent activity tags. 3. Employees at 100% utilisation excluded. 4. Structured context + requirement sent to AI provider. 5. AI returns ranked JSON array of matches with reasons and suggested allocation %. 6. Results displayed. Note shown that results are AI-generated. |
| **Alternate Flow A** | Input is off-topic (e.g. "what is the weather") → AI prompt guardrail returns `[]` → "Ensure your requirement describes a project staffing need" shown. |
| **Alternate Flow B** | Input < 10 characters → client rejects before calling API. |
| **Alternate Flow C** | No team members with free capacity → BusinessRuleException, "No employees with available capacity found". |
| **Alternate Flow D** | AI API key not configured → error "API key not configured". |
| **Postconditions** | Manager sees ranked candidates. May proceed to allocate one of them. |

---

### UC-07: Project Health Recalculation

| Field | Detail |
|---|---|
| **Actor** | Background Scheduler (automated), Admin (manual trigger) |
| **Description** | Evaluates every non-Completed project against health rules and updates the Health field. Also marks missed timesheets for employees who failed to submit. |
| **Preconditions** | API running. Projects and milestones exist. |
| **Main Flow** | 1. Scheduler fires on interval (configurable, default 4 hours). 2. Loads all non-Completed projects with milestones. 3. Applies rules: AtRisk if deadline passed OR ≥2 overdue milestones; Attention if 1 overdue OR deadline ≤14 days; OnTrack otherwise. 4. Updates `Projects.Health` for changed projects. 5. Marks missed timesheets for employees who didn't submit the previous completed week. |
| **Alternate Flow** | Manual trigger by Admin → same logic, immediate execution. |
| **Postconditions** | `Projects.Health` updated. Missed timesheet rows inserted. Manager sees updated health in My Projects. |

---

### UC-08: AI Risk Summary

| Field | Detail |
|---|---|
| **Actor** | Manager, AI Provider |
| **Description** | Manager selects a project and receives an AI-generated plain-English paragraph describing risks — overdue milestones, effort gaps, resource concerns. |
| **Preconditions** | Manager logged in. Project selected has milestones and active allocations. AI API key configured. |
| **Main Flow** | 1. Manager selects project. 2. Application collects: project name, milestone statuses and due dates (including overdue flags), allocated employees with expected hours vs. logged hours (last 4 weeks). 3. Structured context sent to AI with risk analysis prompt. 4. AI returns 3-4 sentence risk paragraph. 5. Displayed with note that it is AI-generated. |
| **Alternate Flow** | Project has no milestones → summary notes absence of milestone data. |
| **Postconditions** | Manager has plain-English risk context to inform decisions. |

---

## 4. Use Case Diagram (Mermaid)

> Note: Mermaid does not natively support UML Use Case diagram syntax. The diagram below uses flowchart with subgraphs to faithfully represent actors, system boundary, and use case relationships.

```mermaid
flowchart LR
    Admin(["👤 Admin"])
    Manager(["👤 Manager"])
    Employee(["👤 Employee"])
    Scheduler(["⚙️ Scheduler"])
    AIProvider(["🤖 AI Provider\nGemini / Groq"])

    subgraph PRM["PRM Tool — System Boundary"]

        subgraph Auth["Authentication"]
            UC01["Login"]
            UC02["Change Password\n(forced on first login)"]
            UC01 --> UC02
        end

        subgraph AdminUC["Admin Features"]
            UC03["Create User Account"]
            UC04["View / Deactivate / Reactivate User"]
            UC05["Reset User Password"]
            UC06["Create Employee Profile"]
            UC07["Update Employee Info"]
            UC08["Deactivate Employee"]
            UC09["Manage Employee Skills\n(Add / Update / Remove)"]
            UC10["Assign Manager to Employee"]
            UC11["Create / Update Project"]
            UC12["Manage Milestones"]
            UC13["View All Allocations"]
            UC14["System Configuration\n(LLM key, provider, interval)"]
            UC15["Trigger Health Recalculation"]
        end

        subgraph ManagerUC["Manager Features"]
            UC16["View Resource Dashboard\n(team bench & capacity)"]
            UC17["Allocate Resource\n(AI-assisted or direct)"]
            UC18["End Allocation"]
            UC19["View My Projects\n(health status)"]
            UC20["View Team Timesheets"]
            UC21["AI Skill Match"]
            UC22["AI Risk Summary"]
        end

        subgraph EmployeeUC["Employee Features"]
            UC23["Submit Timesheet\n(hours + activity tags)"]
            UC24["View My Timesheets"]
            UC25["View My Allocations"]
        end

        subgraph SystemUC["Automated"]
            UC26["Recalculate Project Health"]
            UC27["Mark Missed Timesheets"]
        end

    end

    Admin --> UC01
    Admin --> UC03
    Admin --> UC04
    Admin --> UC05
    Admin --> UC06
    Admin --> UC07
    Admin --> UC08
    Admin --> UC09
    Admin --> UC10
    Admin --> UC11
    Admin --> UC12
    Admin --> UC13
    Admin --> UC14
    Admin --> UC15

    Manager --> UC01
    Manager --> UC16
    Manager --> UC17
    Manager --> UC18
    Manager --> UC19
    Manager --> UC20
    Manager --> UC21
    Manager --> UC22

    Employee --> UC01
    Employee --> UC23
    Employee --> UC24
    Employee --> UC25

    Scheduler --> UC26
    Scheduler --> UC27

    UC21 --> AIProvider
    UC22 --> AIProvider
    UC17 -.->|"uses AI\n(optional)"| AIProvider
```

---

## 5. Entities List

| # | Entity | Type | Description |
|---|---|---|---|
| 1 | **Roles** | Master | Defines the three system roles — Admin, Manager, Employee |
| 2 | **Permissions** | Master | Atomic actions a role may perform (e.g. `Users.Create`) |
| 3 | **RolePermissions** | Junction | Many-to-many link between Roles and Permissions |
| 4 | **Users** | Core | Login credentials. Each user belongs to exactly one Role |
| 5 | **Resources** | Core | Person profile (name, department). Linked 1:1 to a User account |

---

## 6. ER Diagram Explanation

### Roles → Users (1 : N)
One role is assigned to many users. `Users.RoleId` is a non-nullable FK to `Roles.Id`. Storing the role directly on the user row keeps authentication queries simple — a single join resolves the user's permissions at login time.

### Roles ↔ Permissions (M : N via RolePermissions)
A role can have many permissions and a permission can belong to many roles. The `RolePermissions` junction table holds only the two FK columns as a composite primary key. `ON DELETE CASCADE` on both FKs means removing a role or permission automatically cleans up the junction rows.

**BRD-aligned permission assignments:**

| Resource | Permission | Admin | Manager | Employee | BRD Source |
|---|---|:---:|:---:|:---:|---|
| Users | Create / Read / Update / Delete | ✓ | | | Phase 2 — Admin only |
| Resources | Create / Update / Delete | ✓ | | | Phase 3 — Admin only |
| Resources | Read | ✓ | ✓ | ✓ | Phase 3 — all roles (scoped in service) |
| Skills | Create / Read / Update / Delete | ✓ | ✓ | | Phase 3 — "Skills endpoints allow Admin and Manager" |
| Projects | Create / Delete | ✓ | | | Phase 4 — Admin only |
| Projects | Read / Update | ✓ | ✓ | | Phase 4 — "Admin and Manager" |
| Milestones | Create / Read / Update | ✓ | ✓ | | Phase 4 — "Admin and Manager" |
| Allocations | Create / Delete | ✓ | ✓ | | Phase 5 — Manager allocates resources |
| Allocations | Read | ✓ | ✓ | ✓ | Employee views own allocations |
| Timesheets | Create | | | ✓ | Phase 6 — Employee submits |
| Timesheets | Read | ✓ | ✓ | ✓ | Admin all / Manager team / Employee own |
| SystemConfig | Read / Update | ✓ | | | Phase 9 — Admin only |
| AI | Use (Read) | | ✓ | | AI Skill Match + Risk Summary (Manager only) |

### Users → Resources (1 : 0..1)
Not every user has a resource profile — an Admin is a system operator, not a managed person. The `Resources.UserId` FK is marked `UNIQUE`, enforcing the 1:1 upper bound. The relationship is optional on the Resource side: an account can exist without a profile.

### Permission naming convention
Permissions follow `<Resource>.<Action>` format (e.g. `Users.Create`, `Resources.Read`). This makes RBAC checks readable in code: `if (user.HasPermission("Users.Create"))`.

---

## 7. ER Diagram (Mermaid)

```mermaid
erDiagram

    Roles {
        int       Id           PK
        nvarchar  Name         UK "Admin | Manager | Employee"
        nvarchar  Description
        datetime2 CreatedAt
    }

    Permissions {
        int       Id           PK
        nvarchar  Name         UK "e.g. Projects.Read"
        nvarchar  Resource        "Users | Resources | Skills | Projects | Milestones | Allocations | Timesheets | SystemConfig | AI"
        nvarchar  Action          "Create | Read | Update | Delete | Use"
        nvarchar  Description
        datetime2 CreatedAt
    }

    RolePermissions {
        int RoleId       PK "FK to Roles.Id"
        int PermissionId PK "FK to Permissions.Id"
    }

    Users {
        int       Id                  PK
        nvarchar  Username            UK
        nvarchar  Email               UK
        nvarchar  FullName
        nvarchar  PasswordHash
        nvarchar  Role                   "Admin | Manager | Employee"
        int       RoleId              FK "FK to Roles.Id"
        bit       IsActive               "Default 1"
        bit       ForcePasswordChange    "Default 1 — cleared after first login"
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Employees {
        int       Id         PK
        int       UserId     FK "FK to Users.Id (unique)"
        nvarchar  FullName
        nvarchar  Department
        nvarchar  Status        "Bench | Allocated"
        int       ManagerId  FK "FK to Users.Id (nullable)"
        bit       IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Skills {
        int      Id       PK
        nvarchar Name     UK
        nvarchar Category
    }

    EmployeeSkills {
        int       Id               PK
        int       EmployeeId       FK "FK to Employees.Id"
        int       SkillId          FK "FK to Skills.Id"
        nvarchar  ProficiencyLevel    "Beginner | Intermediate | Expert"
        datetime2 CreatedAt
    }

    Projects {
        int       Id               PK
        nvarchar  Name
        nvarchar  Description
        date      StartDate
        date      EndDate
        nvarchar  Status              "Planned | Active | OnHold | Completed"
        int       ManagerId        FK "FK to Users.Id"
        int       TotalStoryPoints
        nvarchar  Health              "OnTrack | Attention | AtRisk"
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Milestones {
        int       Id          PK
        int       ProjectId   FK "FK to Projects.Id"
        nvarchar  Title
        date      DueDate
        int       StoryPoints
        nvarchar  Status         "Pending | InProgress | Completed | Overdue"
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Allocations {
        int       Id                 PK
        int       EmployeeId         FK "FK to Employees.Id"
        int       ProjectId          FK "FK to Projects.Id"
        int       UtilisationPercent    "1–100, max 100 per employee per period"
        date      FromDate
        date      ToDate
        bit       IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Timesheets {
        int       Id            PK
        int       EmployeeId    FK "FK to Employees.Id"
        date      WeekStartDate    "Unique per employee per week"
        decimal   TotalHours
        nvarchar  Status           "Submitted | Missed"
        datetime2 SubmittedAt
        datetime2 CreatedAt
    }

    TimesheetEntries {
        int       Id          PK
        int       TimesheetId FK "FK to Timesheets.Id"
        int       ProjectId   FK "FK to Projects.Id"
        decimal   HoursWorked
        datetime2 CreatedAt
    }

    ActivityTags {
        int       Id               PK
        int       TimesheetEntryId FK "FK to TimesheetEntries.Id"
        nvarchar  TagName
        datetime2 CreatedAt
    }

    SystemConfigurations {
        int       Id          PK
        nvarchar  Key         UK "LLMProvider | LLMApiKey | SchedulerInterval | MaxWeeklyHours"
        nvarchar  Value
        datetime2 UpdatedAt
        int       UpdatedById FK "FK to Users.Id (nullable)"
    }

    Roles            ||--o{ RolePermissions      : "has"
    Permissions      ||--o{ RolePermissions      : "granted via"
    Roles            ||--o{ Users                : "defines role of"
    Users            ||--o| Employees            : "has profile"
    Users            ||--o{ Employees            : "manages"
    Users            ||--o{ Projects             : "owns"
    Users            ||--o{ SystemConfigurations : "last updated by"
    Employees        ||--o{ EmployeeSkills       : "has"
    Skills           ||--o{ EmployeeSkills       : "used in"
    Projects         ||--o{ Milestones           : "has"
    Employees        ||--o{ Allocations          : "allocated to"
    Projects         ||--o{ Allocations          : "includes"
    Employees        ||--o{ Timesheets           : "submits"
    Timesheets       ||--|{ TimesheetEntries     : "broken into"
    Projects         ||--o{ TimesheetEntries     : "logged against"
    TimesheetEntries ||--|{ ActivityTags         : "tagged with"
```

---

## 8. Classes List

### Domain Layer

| Class | Responsibility |
|---|---|
| `User` | Login account entity |
| `Employee` | HR profile entity with navigation to skills and allocations |
| `Skill` | Master skill lookup |
| `EmployeeSkill` | Junction entity with proficiency |
| `Project` | Project entity with health status |
| `Milestone` | Project checkpoint |
| `Allocation` | Employee-project link with utilisation % |
| `Timesheet` | Weekly submission header |
| `TimesheetEntry` | Per-project hours within a timesheet |
| `ActivityTag` | Work type tag on a timesheet entry |
| `SystemConfiguration` | Runtime key-value config row |

### Application Layer — Service Interfaces

| Interface | Responsibility |
|---|---|
| `IAuthService` | Login, change password |
| `IUserService` | CRUD for user accounts |
| `IEmployeeService` | Employee profiles, deactivation |
| `ISkillService` | Skill management per employee |
| `IProjectService` | Project CRUD |
| `IMilestoneService` | Milestone CRUD and status updates |
| `IAllocationService` | Create/end allocations with 100% cap validation |
| `ITimesheetService` | Submit timesheets, mark missed |
| `IProjectHealthService` | Recalculate health for all active projects |
| `IAIService` | AI provider contract: match resources, generate risk summary |
| `IAIAssistantService` | Orchestrates DB query → AI call → result |
| `ISystemConfigService` | Read/update system configuration settings |

### Infrastructure Layer — Key Implementations

| Class | Responsibility |
|---|---|
| `GenericRepository<T>` | Base CRUD for all repositories (DRY) |
| `EmployeeRepository` | + `GetByManagerIdAsync`, `GetWithSkillsAsync` |
| `ProjectRepository` | + `GetWithAllocationsAsync`, `GetByManagerIdAsync` |
| `AllocationRepository` | + `GetAllActiveAsync`, `GetActiveByEmployeeIdAsync` |
| `TimesheetRepository` | + `GetRecentWithTagsAsync` |
| `SystemConfigurationRepository` | + `GetByKeyAsync`, `GetValueAsync` |
| `GeminiAIService` | Calls Google Gemini API, builds prompts, parses JSON |
| `GroqAIService` | Calls Groq API (Llama 3), same prompt/parse logic |
| `AIServiceRouter` | Reads config from DB, resolves correct AI service at call time |
| `ProjectHealthScheduler` | `BackgroundService`, runs health + missed-timesheet jobs |
| `JwtTokenService` | Creates JWT bearer tokens |
| `BCryptPasswordHasher` | Hashes and verifies passwords |

### API Layer

| Class | Responsibility |
|---|---|
| `ExceptionHandlingMiddleware` | Maps domain exceptions to HTTP status codes |
| `AuthController` | POST /login, POST /change-password |
| `UsersController` | CRUD for user accounts |
| `EmployeesController` | Employee profiles + skills |
| `ProjectsController` | Projects + health recalculation |
| `AllocationsController` | Create/end allocations |
| `TimesheetsController` | Submit + view timesheets |
| `AIAssistantController` | Match resources, risk summary |
| `SystemConfigController` | Read/update system settings |

---

## 9. Class Diagram Explanation

The diagram is split into three focused views to remain readable.

**View A — Domain Model:** Shows all 11 entities and their relationships.

**View B — Service Architecture:** Shows how Application interfaces connect to Infrastructure implementations, following Dependency Inversion. Controllers depend only on interfaces.

**View C — AI Strategy Pattern:** Shows how `AIServiceRouter` implements the Strategy Pattern — it holds no AI logic itself, but selects and delegates to the right AI service at runtime based on DB configuration.

---

## 10. Class Diagram (Mermaid)

### View A — Domain Model (Entities)

```mermaid
classDiagram
    class User {
        +int Id
        +string Username
        +string Email
        +string FullName
        +string PasswordHash
        +string Role
        +bool IsActive
        +bool ForcePasswordChange
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }

    class Employee {
        +int Id
        +int UserId
        +string FullName
        +string Department
        +string Status
        +int? ManagerId
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +User User
        +ICollection~EmployeeSkill~ Skills
        +ICollection~Allocation~ Allocations
    }

    class Skill {
        +int Id
        +string Name
        +string Category
    }

    class EmployeeSkill {
        +int Id
        +int EmployeeId
        +int SkillId
        +string ProficiencyLevel
        +Employee Employee
        +Skill Skill
    }

    class Project {
        +int Id
        +string Name
        +string Description
        +DateOnly StartDate
        +DateOnly EndDate
        +string Status
        +int ManagerId
        +int TotalStoryPoints
        +string Health
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +ICollection~Milestone~ Milestones
        +ICollection~Allocation~ Allocations
    }

    class Milestone {
        +int Id
        +int ProjectId
        +string Title
        +DateOnly DueDate
        +int StoryPoints
        +string Status
    }

    class Allocation {
        +int Id
        +int EmployeeId
        +int ProjectId
        +int UtilisationPercent
        +DateOnly FromDate
        +DateOnly ToDate
        +bool IsActive
        +Employee Employee
        +Project Project
    }

    class Timesheet {
        +int Id
        +int EmployeeId
        +DateOnly WeekStartDate
        +decimal TotalHours
        +string Status
        +DateTime? SubmittedAt
        +ICollection~TimesheetEntry~ Entries
    }

    class TimesheetEntry {
        +int Id
        +int TimesheetId
        +int ProjectId
        +decimal HoursWorked
        +ICollection~ActivityTag~ ActivityTags
    }

    class ActivityTag {
        +int Id
        +int TimesheetEntryId
        +string TagName
    }

    class SystemConfiguration {
        +int Id
        +string Key
        +string Value
        +DateTime UpdatedAt
        +int? UpdatedById
    }

    User "1" --> "0..1" Employee : has profile
    User "1" --> "0..*" Employee : manages
    User "1" --> "0..*" Project : owns
    Employee "1" *-- "0..*" EmployeeSkill : has
    Skill "1" --> "0..*" EmployeeSkill : assigned via
    Project "1" *-- "0..*" Milestone : contains
    Employee "1" --> "0..*" Allocation : allocated via
    Project "1" --> "0..*" Allocation : includes
    Employee "1" *-- "0..*" Timesheet : submits
    Timesheet "1" *-- "1..*" TimesheetEntry : broken into
    TimesheetEntry "1" *-- "0..*" ActivityTag : tagged with
```

---

### View B — Service Architecture (Dependency Inversion)

```mermaid
classDiagram
    direction TB

    class IAllocationService {
        <<interface>>
        +CreateAllocationAsync(request) Task~AllocationDto~
        +EndAllocationAsync(allocationId, managerId) Task
        +GetAllActiveAsync() Task~IEnumerable~
        +GetByProjectAsync(projectId) Task~IEnumerable~
    }

    class AllocationService {
        -IAllocationRepository _allocRepo
        -IEmployeeRepository _empRepo
        -IProjectRepository _projRepo
        +CreateAllocationAsync(request) Task~AllocationDto~
        +EndAllocationAsync(id, managerId) Task
    }

    class IProjectHealthService {
        <<interface>>
        +RecalculateAllAsync() Task
    }

    class ProjectHealthService {
        -IProjectRepository _projectRepo
        +RecalculateAllAsync() Task
    }

    class ITimesheetService {
        <<interface>>
        +SubmitAsync(request, employeeId) Task~TimesheetDto~
        +MarkMissedTimesheetsAsync() Task
        +GetByEmployeeAsync(employeeId) Task~IEnumerable~
    }

    class TimesheetService {
        -ITimesheetRepository _timesheetRepo
        -IAllocationRepository _allocRepo
        -ISystemConfigService _configService
        +SubmitAsync(request, employeeId) Task
        +MarkMissedTimesheetsAsync() Task
    }

    class ISystemConfigService {
        <<interface>>
        +GetAllAsync() Task~SystemConfigSnapshot~
        +UpdateLlmApiKeyAsync(key, userId) Task
        +UpdateLlmProviderAsync(provider, userId) Task
        +GetMaxWeeklyHoursAsync() Task~int~
        +GetLlmProviderAsync() Task~string~
        +GetLlmApiKeyAsync() Task~string~
    }

    class SystemConfigService {
        -ISystemConfigurationRepository _repo
        -IDateTimeProvider _dateTime
        +GetAllAsync() Task~SystemConfigSnapshot~
        +UpdateLlmApiKeyAsync(key, userId) Task
    }

    class AllocationsController {
        -IAllocationService _service
        +Create(request) Task~IActionResult~
        +End(id) Task~IActionResult~
    }

    class ProjectsController {
        -IProjectService _service
        -IProjectHealthService _healthService
        +RecalculateHealth() Task~IActionResult~
    }

    class SystemConfigController {
        -ISystemConfigService _service
        +GetAll() Task~IActionResult~
        +UpdateProvider(request) Task~IActionResult~
        +UpdateApiKey(request) Task~IActionResult~
    }

    IAllocationService <|.. AllocationService : implements
    IProjectHealthService <|.. ProjectHealthService : implements
    ITimesheetService <|.. TimesheetService : implements
    ISystemConfigService <|.. SystemConfigService : implements

    AllocationsController --> IAllocationService : depends on
    ProjectsController --> IProjectHealthService : depends on
    SystemConfigController --> ISystemConfigService : depends on

    note for AllocationsController "Controllers depend on\ninterfaces, never on\nconcrete classes (DIP)"
```

---

### View C — AI Strategy Pattern

```mermaid
classDiagram
    direction LR

    class IAIService {
        <<interface>>
        +MatchResourcesAsync(requirement, candidates) Task~IEnumerable~SkillMatchResult~~
        +GenerateRiskSummaryAsync(context) Task~string~
    }

    class GeminiAIService {
        -IHttpClientFactory _factory
        -string _apiKey
        +MatchResourcesAsync(requirement, candidates) Task
        +GenerateRiskSummaryAsync(context) Task~string~
        -CallGeminiAsync(prompt) Task~string~
        -BuildMatchPrompt(req, candidates) string
        -BuildRiskPrompt(context) string
        -StripMarkdown(text) string
    }

    class GroqAIService {
        -IHttpClientFactory _factory
        -string _apiKey
        +MatchResourcesAsync(requirement, candidates) Task
        +GenerateRiskSummaryAsync(context) Task~string~
        -CallGroqAsync(prompt) Task~string~
        -BuildMatchPrompt(req, candidates) string
        -BuildRiskPrompt(context) string
    }

    class AIServiceRouter {
        -ISystemConfigService _configService
        -IConfiguration _appConfig
        -IHttpClientFactory _httpFactory
        +MatchResourcesAsync(requirement, candidates) Task
        +GenerateRiskSummaryAsync(context) Task~string~
        -ResolveAsync() Task~IAIService~
    }

    class IAIAssistantService {
        <<interface>>
        +FindBestResourcesAsync(requirement, managerUserId) Task~IEnumerable~SkillMatchResult~~
        +GetProjectRiskSummaryAsync(projectId) Task~string~
    }

    class AIAssistantService {
        -IEmployeeRepository _empRepo
        -IAllocationRepository _allocRepo
        -ITimesheetRepository _tsRepo
        -IProjectRepository _projRepo
        -ISystemConfigService _configService
        -IAIService _aiService
        +FindBestResourcesAsync(req, managerId) Task
        +GetProjectRiskSummaryAsync(projectId) Task~string~
        -GetMaxWeeklyHoursAsync() Task~int~
    }

    class AIAssistantController {
        -IAIAssistantService _service
        +MatchResources(request) Task~IActionResult~
        +RiskSummary(projectId) Task~IActionResult~
    }

    IAIService <|.. GeminiAIService : implements
    IAIService <|.. GroqAIService  : implements
    IAIService <|.. AIServiceRouter : implements

    AIServiceRouter --> GeminiAIService : creates at runtime
    AIServiceRouter --> GroqAIService  : creates at runtime

    IAIAssistantService <|.. AIAssistantService : implements
    AIAssistantService --> IAIService : delegates to

    AIAssistantController --> IAIAssistantService : depends on

    note for AIServiceRouter "Strategy Pattern:\nReads DB config at call time.\nCreates Gemini or Groq\nbased on LLMProvider setting."
```

---

## 11. Architecture Validation

### Use Cases → Business Requirements

| Use Case | BRD Screen | Mapped? |
|---|---|---|
| Login / Change Password | Screen 1 | ✓ |
| Manage User Accounts | Screen 3.4 | ✓ |
| Manage Employee Profiles + Skills | Screen 3.1 | ✓ |
| Manage Projects + Milestones | Screen 3.2 | ✓ |
| View All Allocations | Screen 3.3 | ✓ |
| System Configuration | Screen 3.5 | ✓ |
| Resource Dashboard | Screen 4.1 | ✓ |
| Allocate Resource (AI + direct) | Screen 4.2 | ✓ |
| My Projects + Health | Screen 4.3 | ✓ |
| Team Timesheets | Screen 4.4 | ✓ |
| AI Skill Match + Risk Summary | Screen 4.5 | ✓ |
| Submit / View Timesheets | Screen 5.1, 5.2 | ✓ |
| View My Allocations | Screen 5.3 | ✓ |
| Background Health + Missed Timesheets | Technical req. | ✓ |

### Entity Validation

| Entity | Required? | Reason |
|---|---|---|
| Users | ✓ | Login, role, credentials |
| Employees | ✓ | HR profile — different concern from login |
| Skills | ✓ | Master lookup enables structured AI matching |
| EmployeeSkills | ✓ | M:N junction, adds proficiency |
| Projects | ✓ | Core entity |
| Milestones | ✓ | Health calculation and risk analysis |
| Allocations | ✓ | Utilisation enforcement, team scoping |
| Timesheets | ✓ | Weekly submission header, missed flag |
| TimesheetEntries | ✓ | Per-project breakdown |
| ActivityTags | ✓ | Powers AI skill matching with real work evidence |
| SystemConfigurations | ✓ | Runtime config without redeployment |

No redundant entities. All 11 are required.

### Class Responsibility Check

| Class | Single Responsibility? |
|---|---|
| `ProjectHealthService` | ✓ — only health recalculation logic |
| `AllocationService` | ✓ — only allocation create/end + 100% cap |
| `TimesheetService` | ✓ — only timesheet submit + missed marking |
| `AIServiceRouter` | ✓ — only route to correct AI service |
| `GeminiAIService` / `GroqAIService` | ✓ — only HTTP call to their respective APIs |
| `ExceptionHandlingMiddleware` | ✓ — only exception → HTTP status mapping |
| `GenericRepository<T>` | ✓ — only CRUD, no business logic |

### Normalisation Check

- No repeating groups — activity tags in their own table
- No partial key dependencies — all non-key columns depend on the full PK
- No transitive dependencies — `Projects.Health` is recomputed from milestone data, not derived from another non-key column
- Soft deletes via `IsActive` instead of hard deletion — history preserved

---

## 12. Assumptions Made

1. **One Manager per Employee** — `Employees.ManagerId` is a single nullable FK. If needed in future this could become a many-to-many manager-employee relationship.

2. **One Manager per Project** — `Projects.ManagerId` is a single FK. Project co-ownership is not in scope.

3. **Scheduler interval is in hours** — the `SchedulerInterval` config value is interpreted as whole hours. Sub-hour precision is not needed.

4. **MaxWeeklyHours applies uniformly** — the same cap applies to all employees. Per-employee or per-contract hours are not in scope.

5. **AI provider switch takes effect immediately** — because `AIServiceRouter.ResolveAsync()` reads the DB on every call, changing provider in System Configuration affects the very next AI request without restarting.

6. **Scheduler interval change requires restart** — `ProjectHealthScheduler` reads the interval once at startup via `ISystemConfigService`. Changing it in the DB only takes effect on next API restart. This is a known limitation noted in DB_SCHEMA.md.

7. **Activity tags are free text stored as strings** — the console shows a fixed pick list for UX convenience, but the tag value stored is the full string. The "Other" option allows custom text.

---

## 13. Recommended Improvements

| Area | Current | Improvement |
|---|---|---|
| **Scheduler interval** | Read once at startup | Read from DB on each fire so changes take effect without restart |
| **Pagination** | All lists load in full | Add `page` / `pageSize` query params to employee, project, and timesheet endpoints for large datasets |
| **Timesheet approval** | Submit only, no approve/reject | Add Timesheet `Status` values: Pending / Approved / Rejected with Manager action |
| **Multi-manager projects** | One manager per project | `ProjectManagers` junction table for co-owned projects |
| **Audit log** | Only `UpdatedAt` timestamps | Dedicated `AuditLog` table: who changed what, when, old vs new value |
| **EF Core Migrations** | Manual SQL scripts | Use `dotnet ef migrations add` for tracked, rollback-capable schema changes |
| **Refresh tokens** | JWT expires in 8h, then re-login | Issue refresh tokens so long sessions stay alive without re-entering credentials |
| **AI response caching** | Every call hits the API | Cache risk summaries per project for 1 hour to reduce API costs |
| **Manager visibility** | Scoped to direct team | Option for cross-team visibility with explicit permission grants |
