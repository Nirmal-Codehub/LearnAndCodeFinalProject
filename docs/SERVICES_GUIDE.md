# PRM Tool — Services & Patterns Guide

---

## Architecture Overview

```
ConsoleClient  →  API  →  Application  →  Infrastructure  →  SQL Server
(Console UI)    (REST)   (Services)       (Repos + AI)       (PRMToolDb)
```

The project follows **Clean Architecture** — each layer only depends on the one above it, never the other way around. Business logic lives in the Application layer and never touches HTTP or database code directly.

---

## Patterns Used

| Pattern | Where | Why |
|---------|-------|-----|
| **Repository Pattern** | Infrastructure layer | Abstracts all SQL — services never write EF queries directly |
| **Strategy Pattern** | AI Service Router | Swaps AI provider (Gemma / Gemini / Groq) at runtime without changing code |
| **Dependency Injection** | Everywhere | All services get their dependencies via constructor — easy to test and swap |
| **DTO / Record types** | Application layer | Data moves between layers as immutable C# records, not EF entities |
| **DateTime abstraction** | `IDateTimeProvider` | Makes business rules time-testable without mocking the system clock |

---

## Application Services

### EmployeeService
**Interface:** `IEmployeeService`

Manages employee profiles — who exists, what skills they have, who they report to.

| Method | What it does |
|--------|-------------|
| `CreateEmployeeAsync` | Creates a profile; validates the user exists and isn't already an employee |
| `GetAllEmployeesAsync` | Returns all employees; optionally filter by status or department |
| `GetTeamByManagerIdAsync` | Returns only the direct reports of one manager |
| `GetByUserIdAsync` | Looks up an employee by their login user ID |
| `GetEmployeeDetailAsync` | Full profile — skills, active allocations, manager name |
| `UpdateEmployeeAsync` | Changes name or department |
| `DeactivateEmployeeAsync` | Marks employee inactive |
| `AssignManagerAsync` | Sets who someone reports to; validates the manager has the right role |

**Key detail:** Utilisation % is not stored in the database. It is calculated on the fly by summing all active allocation percentages for that employee.

---

### AllocationService
**Interface:** `IAllocationService`

Controls which employee works on which project and at what capacity.

| Method | What it does |
|--------|-------------|
| `CreateAllocationAsync` | Allocates an employee; validates no overlap, total ≤ 100%, manager owns the project |
| `EndAllocationAsync` | Deactivates an allocation; automatically sets employee back to Bench if they have no other active allocations |
| `GetAllAllocationsAsync` | All active allocations across the org |
| `GetProjectAllocationsAsync` | All active allocations for one project |
| `GetEmployeeAllocationsAsync` | All active allocations for one employee |

**Key detail:** Employee status (Bench / Allocated) is managed automatically here. You don't set it manually.

---

### ProjectService
**Interface:** `IProjectService`

Manages projects, milestones, and health status.

| Method | What it does |
|--------|-------------|
| `CreateProjectAsync` | Creates a project; validates end date > start date and manager role |
| `GetAllProjectsAsync` | All projects with their milestones |
| `GetManagerProjectsAsync` | Projects owned by a specific manager |
| `GetProjectDetailAsync` | Full detail — milestones, allocations, and auto-generated risk flags |
| `UpdateProjectAsync` | Updates any project field |
| `UpdateProjectHealthAsync` | Updates just the health indicator (OnTrack / Attention / AtRisk) |

**Key detail:** `GetProjectDetailAsync` automatically computes risk flags — overdue milestones, passed deadline, and health warnings — without storing them in the database.

---

### TimesheetService
**Interface:** `ITimesheetService`

Handles weekly timesheet submission and team visibility.

| Method | What it does |
|--------|-------------|
| `SubmitTimesheetAsync` | Employee submits a week; validates: Monday start date, no duplicate for that week, only projects they're allocated to, total ≤ 80 hours |
| `GetEmployeeTimesheetHistoryAsync` | All timesheets for one employee, newest first |
| `GetTimesheetDetailAsync` | One timesheet with all entries and activity tags |
| `GetTeamTimesheetsByWeekAsync` | Manager view — shows all team members for a given week, marks missing ones as "Not Submitted" |
| `HasMissingTimesheetAsync` | Checks if an employee missed last week |
| `MarkMissedTimesheetsAsync` | Scheduler job — inserts "Missed" records for everyone who forgot to submit |

**Key detail:** Each timesheet entry can have **activity tags** (e.g. `react-components`, `docker-deployment`). These tags are harvested by the AI service as evidence of recent work.

---

### AIAssistantService
**Interface:** `IAIAssistantService`

Prepares database context and delegates to the AI provider.

| Method | What it does |
|--------|-------------|
| `FindBestResourcesAsync` | Builds candidate list from all org employees with free capacity → sends to AI with a plain-English requirement → returns ranked matches |
| `GetProjectRiskSummaryAsync` | Loads milestone statuses and logged-vs-expected hours → sends to AI → returns 3–4 sentence risk summary |
| `StaffTeamAsync` | Takes a list of roles → builds the same candidate list → sends all roles to AI in one call → returns assignments + gap reasons |

**Key detail:** Before calling the AI, this service always calculates each employee's free capacity % and pulls their last 28 days of activity tags. The AI never queries the database — it only receives the pre-built candidate context.

---

### SystemConfigService
**Interface:** `ISystemConfigService`

Simple key-value store for runtime settings (LLM provider, API key, scheduler interval, max weekly hours). All other services that need a config value inject this service.

---

## Infrastructure — Repositories

Each repository extends a generic base (`GenericRepository<T>`) that provides `GetById`, `GetAll`, `Add`, `Update`, `Delete`, and `SaveChanges`. Specialised methods are added per repository for business-specific queries.

| Repository | Notable methods |
|-----------|----------------|
| `UserRepository` | `GetByUsernameAsync`, `IsUsernameUniqueAsync`, `IsEmailUniqueAsync` |
| `EmployeeRepository` | `GetAllWithSkillsAsync` (org-wide, includes skills for AI), `GetFilteredAsync` (status + dept filter), `GetWithDetailsAsync` (full profile) |
| `ProjectRepository` | `GetWithAllocationsAsync` (loads allocations + employees), `GetWithMilestonesAsync` |
| `AllocationRepository` | `GetTotalUtilisationInRangeAsync` (capacity check before creating), `GetAllActiveAsync` (AI candidate building) |
| `TimesheetRepository` | `GetRecentWithTagsAsync` (last N days with activity tags — used by AI), `GetTeamTimesheetsByWeekAsync` |
| `SkillRepository` | `AddEmployeeSkillAsync`, `UpdateEmployeeSkillAsync`, `RemoveEmployeeSkillAsync` |
| `MilestoneRepository` | `GetOverdueMilestonesAsync` |

---

## Infrastructure — AI Router (Strategy Pattern)

```
IAIService (interface)
    │
    ├── AIServiceRouter          ← registered in DI
    │       │ reads DB config
    │       ▼
    │   resolves at runtime to one of:
    │       ├── GemmaAIService   (Ollama-compatible, internal server)
    │       ├── GeminiAIService  (Google Generative AI)
    │       └── GroqAIService    (Groq cloud, Llama 3)
```

`AIServiceRouter` is what the application registers as `IAIService`. When any AI method is called, it reads the `LLMProvider` key from `SystemConfigurations`, instantiates the correct service, and delegates. This means the provider can be switched from the Admin UI at any time — no restart needed.

Fallback chain: `SystemConfigurations DB` → `appsettings.Development.json` → default (Gemini).

---

## Data Flow — Example: Manager runs "Find Best Resource"

```
1. Manager types "need a React developer" in ConsoleClient
2. ConsoleClient → POST /api/ai/match-resources  { requirement }
3. AIAssistantController → AIAssistantService.FindBestResourcesAsync()
4. Service loads:
     - All employees with skills (EmployeeRepository)
     - All active allocations (AllocationRepository)
     - Recent timesheets + activity tags (TimesheetRepository)
5. Builds CandidateContext list (free%, skills, tags)
6. Calls AIServiceRouter.MatchResourcesAsync()
7. Router reads DB → "Gemma" → creates GemmaAIService
8. GemmaAIService builds structured prompt → POST to Gemma server
9. Gemma returns JSON array of matches
10. Service parses → returns List<SkillMatchResult>
11. API returns 200 OK with results
12. ConsoleClient displays ranked table
```
