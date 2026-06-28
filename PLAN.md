# PRM Tool - Implementation Plan

**Project:** Project & Resource Management Tool  
**Type:** Learn & Code Final Project  
**Developer:** Junior Developer  
**Stack:** .NET 10, ASP.NET Core, EF Core, SQL Server, Console App

---

## What I'm Building

A console-based application for an IT company called TechServe Solutions. The problem they have is simple but annoying - managers spend hours every week going through spreadsheets trying to figure out who is free, who has what skills, and whether their projects are on track.

This tool replaces that. It has:
- A **REST API** that handles all the data and business logic
- A **Console Client** that the users interact with
- A **background scheduler** that checks project health every few hours
- **AI integration** so managers can search for resources using plain English

Three roles: **Admin** (manages system), **Manager** (runs projects, allocates people), **Employee** (logs timesheets).

---

## Why Clean Architecture

When I first started planning this I thought I'd just put everything in one project. But I recently learned about Clean Architecture in my training and it made a lot of sense once I understood why.

The basic idea is - separate your code into layers, and the inner layers don't know about the outer layers. The business logic doesn't care whether the data comes from SQL Server or MongoDB. The domain models don't care about HTTP or JSON.

Here's how I split it:

```
PRM.Domain
  └── Entities, Enums, Exceptions, Repository Interfaces
      (no NuGet packages, pure C# only)

PRM.Application
  └── Service interfaces, DTOs, Validators, Result wrapper
      (depends only on Domain)

PRM.Infrastructure
  └── EF Core, Repositories, BCrypt, JWT, AI Services, Scheduler
      (implements the interfaces defined in Application)

PRM.API
  └── Controllers, Middleware, Program.cs
      (depends on Application, Infrastructure is registered here via DI)

PRM.ConsoleClient
  └── All the console screens, HTTP client, session manager
      (completely standalone, communicates with API over HTTP only)
```

The dependency rule: **arrows always point inward**. Domain never imports from Infrastructure. Application never imports from Infrastructure. This is the key rule.

At first I wasn't sure why the ConsoleClient doesn't reference the Application project directly to share DTOs. The reason is - if I did that, the Console would be tightly coupled to the Application layer. If I change a DTO, the console breaks even if the API contract is the same. By communicating only over HTTP/JSON, they're completely independent.

---

## Database Design

I have 11 tables. Here's the simplified relationship:

```
Users (1) ──── (1) Employees
Users (1) ──── (N) Projects          ← Manager owns projects
Employees (N) ──── (N) Skills        ← via EmployeeSkills table
Employees (1) ──── (N) Allocations
Projects  (1) ──── (N) Allocations
Projects  (1) ──── (N) Milestones
Employees (1) ──── (N) Timesheets
Timesheets (1) ──── (N) TimesheetEntries
TimesheetEntries (1) ──── (N) ActivityTags
```

**Important business rules I'm enforcing in the database:**
- `Allocations`: `UtilisationPercent` must be between 1 and 100 (check constraint)
- `Allocations`: `ToDate` must be after `FromDate` (check constraint)
- `Timesheets`: one row per employee per week (unique constraint on EmployeeId + WeekStartDate)
- `Users`: username and email must be unique

The application also has a business rule: the **sum of UtilisationPercent** across all overlapping allocations for the same employee cannot exceed 100. I can't do this with just a DB constraint - it has to be checked in `AllocationService` before saving.

---

## Authentication Design

- Passwords are hashed using **BCrypt** before storing (work factor 10)
- On login, the API returns a **JWT** with userId, full name, role, and a `forcePasswordChange` flag
- The console client stores the JWT in memory (`SessionManager`) and attaches it to every request as a Bearer token
- The API validates the token on every request using JWT middleware
- If `forcePasswordChange` is true, the console blocks all screens except the Change Password screen

First Admin is created by a seed script (`DatabaseSeeder.cs`) that runs on API startup. Credentials are `admin / Admin@1234`. The user is forced to change this on first login.

---

## How I'm Applying SOLID

I want to be honest - I just learned these principles a few months ago so I'm still figuring out how to apply them naturally. Here's where I'm using them:

### Single Responsibility Principle (S)
Every class does exactly one job.
- `BCryptPasswordHasher` - only hashes passwords
- `JwtTokenService` - only creates tokens
- `AllocationService` - only handles allocation business logic
- Controllers don't have any business logic - they just call services and return responses

### Open/Closed Principle (O)
The best example is the AI feature. I defined an `IAIService` interface:
```csharp
public interface IAIService
{
    Task<IEnumerable<SkillMatchResult>> MatchResourcesAsync(...);
    Task<string> GenerateRiskSummaryAsync(...);
}
```
I have `GeminiAIService` and `GroqAIService` that both implement this. If tomorrow someone asks me to add OpenAI support, I just create `OpenAIService : IAIService` - I don't change any existing code. That's open for extension, closed for modification.

### Liskov Substitution Principle (L)
My `UserRepository`, `EmployeeRepository`, etc. all extend `GenericRepository<T>`. Anywhere the code expects a `IGenericRepository<User>`, a `UserRepository` works perfectly fine without any surprises. The child classes don't break the parent's behavior.

### Interface Segregation Principle (I)
I could have made one big `IService` interface with everything. Instead I split by feature:
- `IAuthService` - only login and change password
- `ITimesheetService` - only timesheet operations
- `IProjectService` - only project operations

No class has to implement methods it doesn't need.

### Dependency Inversion Principle (D)
Controllers receive their dependencies as interfaces, injected by the DI container:
```csharp
// Controller gets IAuthService, NOT AuthService
public AuthController(IAuthService authService)
{
    _authService = authService;
}
```
The controller doesn't know or care which concrete class is behind that interface. This makes it easy to test (I can pass a mock) and easy to swap implementations.

---

## Design Patterns

### Repository Pattern
All database access goes through repositories. I have a `GenericRepository<T>` base class with the common operations (GetById, GetAll, Add, Update, Delete, SaveChanges). Each entity has its own repository that extends this and adds any specific queries it needs.

Why I like this: if I ever needed to swap EF Core for something like Dapper, I only change the repository implementations. The services don't know how data is fetched.

### Strategy Pattern
For AI providers. Both `GeminiAIService` and `GroqAIService` implement `IAIService`. An `AIServiceResolver` reads the `LLMProvider` value from the `SystemConfigurations` table and returns the right instance. The calling code just uses `IAIService` and doesn't need to know which provider is active.

### Dependency Injection
I'm using the built-in .NET DI container. All services are registered in `DependencyInjection.cs` files, and `Program.cs` calls `AddApplication()` and `AddInfrastructure()`. This wires everything up at startup.

---

## API Endpoints (planned)

```
POST   /api/auth/login
POST   /api/auth/change-password

GET    /api/users                    (Admin)
POST   /api/users                    (Admin)
PUT    /api/users/{id}/reset-password (Admin)
PUT    /api/users/{id}/deactivate    (Admin)
PUT    /api/users/{id}/reactivate    (Admin)

GET    /api/employees                (Admin)
PUT    /api/employees/{id}           (Admin)
PUT    /api/employees/{id}/deactivate (Admin)
PUT    /api/employees/{id}/assign-manager (Admin)

GET    /api/employees/{id}/skills    (Admin)
POST   /api/employees/{id}/skills    (Admin)
PUT    /api/employees/{id}/skills/{skillId} (Admin)
DELETE /api/employees/{id}/skills/{skillId} (Admin)

GET    /api/projects                 (Admin, Manager)
POST   /api/projects                 (Admin)
PUT    /api/projects/{id}            (Admin)

GET    /api/projects/{id}/milestones
POST   /api/projects/{id}/milestones (Admin)
PUT    /api/milestones/{id}/status   (Admin)

GET    /api/allocations              (Admin)
POST   /api/allocations              (Manager)
DELETE /api/allocations/{id}         (Manager - end allocation)

GET    /api/timesheets/my            (Employee)
POST   /api/timesheets               (Employee)
GET    /api/timesheets/team?week=    (Manager)

POST   /api/ai/skill-match           (Manager)
POST   /api/ai/risk-summary/{projectId} (Manager)

GET    /api/config                   (Admin)
PUT    /api/config/{key}             (Admin)
```

---

## How the Console Client Works

The console client is completely separate from the API. It has no project references to Application or Domain. It communicates only over HTTP.

After login, the client holds the JWT in a `SessionManager` class. Every HTTP call goes through `ApiClient`, which automatically adds the `Authorization: Bearer <token>` header.

Each screen extends `BaseScreen` which has a `Show()` method. Navigation is simple - each screen calls the next screen's `Show()` method when needed, or returns to go back.

The Console UI tries to match the exact layout from the BRD spec - box drawing characters for borders, column-aligned tables.

---

## Error Handling

I have an `ExceptionHandlingMiddleware` in the API. It catches all unhandled exceptions and maps them to the right HTTP status code:

| Exception | Status Code |
|-----------|-------------|
| `NotFoundException` | 404 |
| `AllocationConflictException` | 409 Conflict |
| `BusinessRuleException` | 400 Bad Request |
| `DomainException` (base) | 400 Bad Request |
| `UnauthorizedAccessException` | 401 |
| Anything else | 500 |

The console client reads the error message from the response body and shows it to the user.

---

## Things I'm Still Figuring Out

1. **IHostedService for the scheduler** - I haven't used this before. I know it's a background service that runs with the app, and I can read the interval from the database config.

2. **AI API calls** - Need to look at the Gemini and Groq API docs. The plan is to use `HttpClient` to call their REST APIs and parse the JSON response.

3. **How to handle the "missed timesheet" logic in the scheduler** - I think the logic is: for every active employee, for every week that has passed since their last allocation started, if there's no Timesheet record for that week, insert one with status = 'Missed'.

4. **Testing** - I haven't written unit tests yet. If I have time after everything else works, I'll add some for the AllocationService since that has the most complex logic.

---

## Commit Strategy

I'll start committing from Phase 1 (Auth) onwards. The Phase 0 setup is already done without commits.

For commit messages I'm trying to follow this format:
```
feat: short description of what the feature does
fix: short description of what was broken
docs: documentation changes
chore: config or setup changes
```

Each phase/feature gets its own commit (or a few commits if the feature is large).

---

## Notes for Myself

- Run `01_CreateDatabase.sql` → `02_CreateTables.sql` → `03_SeedData.sql` to set up the database
- Default connection string uses LocalDB: `(localdb)\mssqllocaldb` - change to `.\SQLEXPRESS` if using SQL Express
- API runs on `https://localhost:5001` by default
- Admin default login: `admin / Admin@1234` (must change on first login)
- LLM API key is configured from the System Configuration screen after logging in as Admin
