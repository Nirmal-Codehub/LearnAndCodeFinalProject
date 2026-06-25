# PRM Tool — Project Structure & File Reference

---

## Solution Layout

```
LearnAndCodeFinalProject/
├── src/
│   ├── PRM.Domain           ← Core domain: entities, enums, exceptions, repo interfaces
│   ├── PRM.Application      ← Business logic: services, DTOs, validators
│   ├── PRM.Infrastructure   ← DB access, AI implementations, security, background jobs
│   ├── PRM.API              ← ASP.NET Core REST API, controllers, middleware
│   └── PRM.ConsoleClient    ← Console UI, screens, API client
├── database/                ← SQL scripts (create tables, seed data)
└── docs/                    ← Documentation (this file, SERVICES_GUIDE.md, AI_FEATURE_GUIDE.md)
```

**Dependency direction:**
```
ConsoleClient  →  API  →  Application  →  Infrastructure
                                ↑                ↑
                           Domain (shared by all layers)
```
No layer references a layer above it. Domain has zero external dependencies.

---

## PRM.Domain

The heart of the system. Contains only pure C# — no EF, no HTTP, no JSON.

### Entities

| File | What it represents |
|------|-------------------|
| `BaseEntity.cs` | Abstract base — gives every entity an `int Id` |
| `User.cs` | A login account (Admin / Manager / Employee) |
| `Employee.cs` | A person's profile — links to a User, has department, status, manager, skills |
| `Skill.cs` | A named skill with a category (Backend / Frontend / DevOps / QA / Other) |
| `EmployeeSkill.cs` | Junction — links Employee + Skill, adds `ProficiencyLevel` |
| `Project.cs` | A project with timeline, health, milestones, allocations |
| `Milestone.cs` | A checkpoint inside a project — has due date, story points, status |
| `Allocation.cs` | Maps one employee to one project at a utilisation % |
| `Timesheet.cs` | One employee's week — holds entries and status (Submitted / Missed) |
| `TimesheetEntry.cs` | One row in a timesheet — hours worked on a specific project |
| `ActivityTag.cs` | A tag on a timesheet entry (e.g. `react-components`) — feeds the AI |
| `SystemConfiguration.cs` | A key-value config row (e.g. `LLMProvider = Gemma`) |

### Enums

All enums stored as strings in the DB via `HasConversion<string>()`.

| File | Values |
|------|--------|
| `UserRole.cs` | `Admin`, `Manager`, `Employee` |
| `EmployeeStatus.cs` | `Bench`, `Allocated` |
| `ProjectStatus.cs` | `Planned`, `Active`, `OnHold`, `Completed` |
| `ProjectHealth.cs` | `OnTrack`, `Attention`, `AtRisk` |
| `MilestoneStatus.cs` | `NotStarted`, `InProgress`, `Done` |
| `TimesheetStatus.cs` | `Submitted`, `Missed` |
| `SkillCategory.cs` | `Backend`, `Frontend`, `DevOps`, `QA`, `Other` |
| `ProficiencyLevel.cs` | `Beginner`, `Intermediate`, `Advanced` |

### Exceptions

| File | When it is thrown |
|------|------------------|
| `DomainException.cs` | Base class — never thrown directly |
| `NotFoundException.cs` | Entity not found by ID — API returns 404 |
| `BusinessRuleException.cs` | Business rule violated (e.g. over-allocated) — API returns 400 |
| `AllocationConflictException.cs` | Total allocation would exceed 100% — API returns 409 |

### Repository Interfaces

Contracts in Domain, implementations in Infrastructure — this keeps the Application layer independent of EF Core.

```
IGenericRepository<T>      ← GetById, GetAll, Add, Update, Delete, SaveChanges
    ├── IUserRepository
    ├── IEmployeeRepository
    ├── ISkillRepository
    ├── IProjectRepository
    ├── IMilestoneRepository
    ├── IAllocationRepository
    ├── ITimesheetRepository
    └── ISystemConfigurationRepository
```

---

## PRM.Application

All business rules live here. No EF imports — only the repository interfaces from Domain.

### Folder Structure

```
Application/
├── Common/
│   ├── Models/
│   │   └── Result.cs                    ← Generic Result<T> wrapper for service return values
│   └── Interfaces/
│       ├── Infrastructure/
│       │   ├── IPasswordHasher.cs       ← Hash + verify passwords
│       │   ├── ITokenService.cs         ← Generate JWT tokens
│       │   └── IDateTimeProvider.cs     ← Abstraction over DateTime.UtcNow
│       └── Services/
│           ├── IAuthService.cs
│           ├── IUserService.cs
│           ├── IEmployeeService.cs      ← Includes EmployeeSummary + EmployeeDetail records
│           ├── ISkillService.cs
│           ├── IProjectService.cs
│           ├── IMilestoneService.cs
│           ├── IAllocationService.cs
│           ├── ITimesheetService.cs
│           ├── ISystemConfigService.cs
│           ├── IProjectHealthService.cs
│           ├── IAIService.cs            ← Core AI: MatchResources, RiskSummary, StaffTeam
│           └── IAIAssistantService.cs   ← High-level: wraps IAIService with DB context
└── Features/
    ├── Auth/
    │   ├── AuthService.cs               ← Login, change password
    │   ├── DTOs/                        ← LoginRequest, LoginResponse, ChangePasswordRequest
    │   └── Validators/                  ← FluentValidation rules for auth requests
    ├── Users/
    │   ├── UserService.cs               ← Create user, list, reset password, deactivate
    │   └── Validators/
    ├── Employees/
    │   ├── EmployeeService.cs           ← Profiles, team, skills, manager assignment
    │   ├── SkillService.cs              ← Add / update / remove skills on an employee
    │   └── Validators/
    ├── Projects/
    │   ├── ProjectService.cs            ← CRUD + risk flags
    │   ├── MilestoneService.cs          ← Add / update milestones inside a project
    │   ├── ProjectHealthService.cs      ← Auto-recalculate health from milestones
    │   └── Validators/
    ├── Allocations/
    │   ├── AllocationService.cs         ← Create / end allocations, conflict detection
    │   └── Validators/
    ├── Timesheets/
    │   └── TimesheetService.cs          ← Submit, view history, team view, mark missed
    ├── SystemConfig/
    │   └── SystemConfigService.cs       ← Read / write LLMProvider, MaxWeeklyHours, etc.
    └── AI/
        └── AIAssistantService.cs        ← Builds candidate context, delegates to IAIService
```

### Validators

Every write operation has a FluentValidation validator in its `Validators/` folder. Validators are registered automatically and called before the service method runs. Examples:
- `CreateUserRequestValidator` — username min 3 chars, valid email, password complexity
- `CreateAllocationRequestValidator` — utilisation 1–100, from date < to date
- `SubmitTimesheetRequestValidator` — week start must be a Monday, entries > 0

---

## PRM.Infrastructure

Implements everything the Application layer needs — EF Core, JWT, BCrypt, AI HTTP calls, background jobs.

### Folder Structure

```
Infrastructure/
├── Persistence/
│   ├── AppDbContext.cs                  ← EF Core context — all DbSets, applies configurations
│   ├── Configurations/                  ← One IEntityTypeConfiguration<T> per entity
│   │   ├── UserConfiguration.cs
│   │   ├── EmployeeConfiguration.cs
│   │   ├── SkillConfiguration.cs
│   │   ├── EmployeeSkillConfiguration.cs
│   │   ├── ProjectConfiguration.cs
│   │   ├── MilestoneConfiguration.cs
│   │   ├── AllocationConfiguration.cs
│   │   ├── TimesheetConfiguration.cs
│   │   ├── TimesheetEntryConfiguration.cs
│   │   ├── ActivityTagConfiguration.cs
│   │   └── SystemConfigurationConfiguration.cs
│   ├── Repositories/
│   │   ├── GenericRepository.cs         ← Base CRUD using EF DbSet<T>
│   │   ├── UserRepository.cs
│   │   ├── EmployeeRepository.cs        ← Heavy Include() chains for skills + allocations
│   │   ├── SkillRepository.cs
│   │   ├── ProjectRepository.cs
│   │   ├── MilestoneRepository.cs
│   │   ├── AllocationRepository.cs
│   │   ├── TimesheetRepository.cs       ← GetRecentWithTagsAsync used by AI
│   │   └── SystemConfigurationRepository.cs
│   └── Seeds/
│       └── DatabaseSeeder.cs            ← Creates admin user + default SystemConfigurations on first run
├── Security/
│   ├── BCryptPasswordHasher.cs          ← Implements IPasswordHasher via BCrypt.Net
│   ├── JwtTokenService.cs               ← Implements ITokenService — creates signed JWT
│   └── DateTimeProvider.cs             ← Implements IDateTimeProvider — wraps DateTime.UtcNow
├── AI/
│   ├── AIServiceRouter.cs               ← Strategy router — reads DB config, returns correct provider
│   ├── GemmaAIService.cs                ← Ollama-compatible HTTP call to 164.52.211.238
│   ├── GeminiAIService.cs               ← Google Generative Language API
│   └── GroqAIService.cs                 ← Groq OpenAI-compatible API
├── BackgroundJobs/
│   └── ProjectHealthScheduler.cs        ← IHostedService — runs on interval, marks missed timesheets + recalculates project health
└── DependencyInjection.cs              ← Registers all repos, services, EF, HTTP clients
```

### EF Configuration Files

Each `*Configuration.cs` file in `Configurations/` sets:
- Table and column names
- String enums via `HasConversion<string>()`
- Foreign key relationships
- Required / nullable columns
- Unique constraints and indexes

This keeps the entity classes clean — no data annotations.

---

## PRM.API

ASP.NET Core Web API. Handles HTTP, authentication, and routing.

### Folder Structure

```
API/
├── Controllers/
│   ├── AuthController.cs            ← POST /api/auth/login, /api/auth/change-password
│   ├── UsersController.cs           ← CRUD on /api/users  (Admin only)
│   ├── EmployeesController.cs       ← /api/employees — profiles, skills
│   ├── ProjectsController.cs        ← /api/projects — projects + milestones
│   ├── AllocationsController.cs     ← /api/allocations — create / end allocations
│   ├── TimesheetsController.cs      ← /api/timesheets — submit + view
│   ├── SystemConfigController.cs    ← /api/config — LLM settings (Admin only)
│   └── AIAssistantController.cs     ← /api/ai/match-resources, /api/ai/staff-team, /api/ai/risk-summary/{id}
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs  ← Catches domain exceptions, maps to HTTP status codes
└── Program.cs                          ← Startup: JWT config, DI registration, middleware pipeline
```

### Controller → Service mapping

| Controller | Service used |
|-----------|-------------|
| `AuthController` | `IAuthService` |
| `UsersController` | `IUserService` |
| `EmployeesController` | `IEmployeeService`, `ISkillService` |
| `ProjectsController` | `IProjectService`, `IMilestoneService` |
| `AllocationsController` | `IAllocationService` |
| `TimesheetsController` | `ITimesheetService` |
| `SystemConfigController` | `ISystemConfigService` |
| `AIAssistantController` | `IAIAssistantService` |

### Exception → HTTP status mapping (Middleware)

| Exception | HTTP Status |
|-----------|------------|
| `NotFoundException` | 404 Not Found |
| `BusinessRuleException` | 400 Bad Request |
| `AllocationConflictException` | 409 Conflict |
| `UnauthorizedAccessException` | 403 Forbidden |
| Anything else | 500 Internal Server Error |

---

## PRM.ConsoleClient

Menu-driven console application. Talks to the API over HTTP. No business logic — only UI and API calls.

### Folder Structure

```
ConsoleClient/
├── Infrastructure/
│   ├── ApiClient.cs          ← GetAsync<T>, PostAsync<T>, PutAsync<T>, DeleteAsync — wraps HttpClient
│   ├── SessionManager.cs     ← Stores JWT token and logged-in user's role/ID in memory
│   └── ConsoleHelper.cs      ← DrawHeader, DrawDivider, WriteError, WriteSuccess, Width constant
├── Models/                   ← Plain C# classes that match API JSON responses
│   ├── ApiResponse.cs        ← Wrapper: bool IsSuccess, T? Data, string? Error
│   ├── LoginResponseModel.cs
│   ├── UserSummaryModel.cs
│   ├── EmployeeSummaryModel.cs   ← Includes Role field for display
│   ├── EmployeeDetailModel.cs    ← Includes Skills, ActiveAllocations, RecentActivityTags
│   ├── ProjectSummaryModel.cs
│   ├── ProjectDetailModel.cs
│   ├── AllocationModel.cs
│   ├── TimesheetModel.cs
│   ├── SystemConfigModel.cs
│   ├── TeamStaffingModels.cs     ← StaffTeamRequestModel, RoleAssignmentModel, RoleGapModel
│   └── AIModels.cs               ← SkillMatchResultModel, RiskSummaryModel
├── Screens/
│   ├── BaseScreen.cs             ← Shared Wait() and RunWithSpinnerAsync<T>()
│   ├── Auth/
│   │   ├── LoginScreen.cs
│   │   └── ChangePasswordScreen.cs
│   ├── Menus/
│   │   ├── AdminMenuScreen.cs    ← Routes to all Admin screens
│   │   ├── ManagerMenuScreen.cs  ← Routes to all Manager screens
│   │   └── EmployeeMenuScreen.cs ← Routes to all Employee screens
│   ├── Admin/
│   │   ├── SystemConfigurationScreen.cs
│   │   ├── CreateUserScreen.cs / ManageUsersScreen.cs / ViewAllUsersScreen.cs
│   │   ├── ResetPasswordScreen.cs / DeactivateUserScreen.cs
│   │   ├── Employees/            ← Create, View, Update, Assign Manager, Manage Skills
│   │   ├── Projects/             ← Create, View, Update, Manage Milestones
│   │   └── Allocations/          ← View, Allocate Employee, End Allocation
│   ├── Manager/
│   │   ├── MyProjectsScreen.cs          ← Manager's projects list
│   │   ├── ResourceDashboardScreen.cs   ← Team utilisation overview
│   │   ├── TeamTimesheetsScreen.cs      ← Team timesheet status by week
│   │   └── AIAssistantScreen.cs         ← Find Resource, Staff Team, Risk Summary
│   └── Employee/
│       ├── ViewMyAllocationsScreen.cs
│       ├── ViewMyTimesheetsScreen.cs
│       └── SubmitTimesheetScreen.cs
└── Program.cs                    ← Entry point — login loop, then routes to role-based menu
```

### How a screen works

Every screen follows the same pattern:
```
1. ConsoleHelper.Clear() + DrawHeader()
2. Load data via ApiClient.GetAsync<T>()
3. Display the data
4. Prompt for input
5. Call ApiClient.PostAsync / PutAsync / DeleteAsync
6. Show success or error
7. Wait() — pause until user presses Enter
```

`RunWithSpinnerAsync<T>()` (in BaseScreen) wraps any slow API call with an animated spinner so the user knows the app is working.

---

## Database Scripts

```
database/
├── 01_CreateDatabase.sql      ← Creates PRMToolDb
├── 02_CreateTables.sql        ← All 11 tables with constraints
├── 03_SeedData.sql            ← SystemConfigurations defaults
├── 04_VerifySetup.sql         ← Sanity check queries
├── 05_WorkshopSchema.sql      ← RBAC extension (Roles, Permissions tables)
├── 06_SeedDummyData.sql       ← Demo employees, skills, projects, timesheets
└── 07_SeedDeepkaTeam.sql      ← Deepka manager + 3 team members for AI testing
```

Run order: `01 → 02 → 03 → 05 → 06 → 07`
