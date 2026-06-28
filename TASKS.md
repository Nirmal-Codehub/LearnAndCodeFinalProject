# PRM Tool - My Task List

This is my task tracker for the **Learn & Code Final Project**.

I'm building a Project & Resource Management tool. The idea is that IT companies waste hours every week hunting through spreadsheets to figure out who is available and what skills they have. This tool fixes that.

There are three types of users - Admin, Manager, and Employee - and each gets a different menu in the console app.

---

## My Tech Stack

| What | Why I chose it |
|------|---------------|
| .NET 10 | Wanted .NET 8 but .NET 10 is what's installed, works the same |
| ASP.NET Core Web API | Backend REST API |
| Entity Framework Core | ORM for database - still getting used to it but it's pretty cool |
| SQL Server | Database |
| Console App (C#) | The UI, talks to the API over HTTP |
| BCrypt.Net | Password hashing - learned you should NEVER store plain text passwords |
| JWT | For auth between the console app and the API |
| FluentValidation | For input validation, cleaner than writing if-else everywhere |

---

## Project Structure

I'm using **Clean Architecture**. I learned about this recently and honestly it makes a lot of sense once you understand it. The main idea is that the core business logic (Domain) should not depend on anything like the database or framework. That way if I wanted to swap SQL Server for something else, I only touch one layer.

```
PRM.Domain          ← no dependencies at all, just C# classes
PRM.Application     ← depends on Domain only (business logic + interfaces)
PRM.Infrastructure  ← implements the interfaces (EF Core, JWT, BCrypt)
PRM.API             ← REST controllers, wires everything together
PRM.ConsoleClient   ← the actual console UI, calls the API
```

---

## SOLID Principles I'm Applying

I recently finished a module on SOLID principles and I want to make sure I actually use them here, not just read about them.

| Principle | Where I'm using it |
|-----------|-------------------|
| **S** - Single Responsibility | Each class does one thing. `BCryptPasswordHasher` only hashes passwords. `JwtTokenService` only generates tokens. Controllers don't contain business logic. |
| **O** - Open/Closed | The AI feature uses a `IAIService` interface. I have `GeminiAIService` and `GroqAIService`. If I want to add another AI provider later I just create a new class, I don't touch the existing ones. |
| **L** - Liskov Substitution | All my repositories extend `GenericRepository<T>`. The specific ones like `UserRepository` can replace the generic one without breaking anything. |
| **I** - Interface Segregation | I split service interfaces by feature. `IAuthService` only has auth methods. `ITimesheetService` only has timesheet methods. I'm not forcing classes to implement things they don't need. |
| **D** - Dependency Inversion | Controllers depend on interfaces (`IAuthService`), not the actual implementation (`AuthService`). The real class is injected by the DI container at runtime. |

---

## Design Patterns I'm Using

1. **Repository Pattern** - All database access goes through repositories. No raw EF Core queries in service classes.
2. **Strategy Pattern** - For AI providers (Gemini/Groq). Both implement the same `IAIService` interface, and I pick which one to use based on a config value in the database.
3. **Dependency Injection** - Everything is wired up in `DependencyInjection.cs` files and registered in `Program.cs`.

---

## Task Checklist

> Legend: `[x]` done | `[ ]` todo | `[~]` in progress

---

### Phase 0 - Project Setup *(no commit, just scaffolding)*

- [x] Create solution file with 5 projects
- [x] Add NuGet packages to each project
- [x] Wire project references (Clean Architecture rule - no backwards dependencies)
- [x] Add appsettings.json with connection string + JWT config
- [x] Set up .gitignore

**Domain Layer:**
- [x] Create all enums (UserRole, EmployeeStatus, ProjectStatus, MilestoneStatus, SkillCategory, ProficiencyLevel, ProjectHealth, TimesheetStatus)
- [x] Create all entities (User, Employee, Skill, EmployeeSkill, Project, Milestone, Allocation, Timesheet, TimesheetEntry, ActivityTag, SystemConfiguration)
- [x] Create domain exceptions (NotFoundException, BusinessRuleException, AllocationConflictException)
- [x] Create repository interfaces (IGenericRepository, IUserRepository, IEmployeeRepository, etc.)

**Application Layer:**
- [x] Create service interfaces (IAuthService, IUserService, IEmployeeService, ISkillService, IProjectService, IMilestoneService, IAllocationService, ITimesheetService, IAIService, ISystemConfigService)
- [x] Create infrastructure contracts (IPasswordHasher, ITokenService, IDateTimeProvider)
- [x] Create Result<T> wrapper class
- [x] Add DI registration stub

**Infrastructure Layer:**
- [x] Create AppDbContext with all DbSet properties
- [x] Create EF Core configurations for every entity (constraints, indexes, relationships)
- [x] Create GenericRepository base class
- [x] Create all entity repositories
- [x] Create BCryptPasswordHasher
- [x] Create JwtTokenService
- [x] Create DateTimeProvider
- [x] Create DatabaseSeeder (first Admin bootstrap)
- [x] Register everything in DependencyInjection.cs

**API Layer:**
- [x] Wire up ExceptionHandlingMiddleware
- [x] Final Program.cs with auth + DI + seeding

**Database:**
- [x] SQL script to create database
- [x] SQL script to create all tables with constraints
- [x] SQL script for seed data

---

### Phase 1 - Authentication *(first real commit)*

**Goal:** Login works end-to-end. Console app can log in and get a JWT back.

- [ ] Create `LoginRequest` and `LoginResponse` DTOs
- [ ] Create `ChangePasswordRequest` DTO
- [ ] Write FluentValidation validators for login and password change
- [ ] Implement `AuthService` - login logic + password change logic
- [ ] Create `AuthController` with POST `/api/auth/login` and POST `/api/auth/change-password`
- [ ] Register AuthService in Application DI
- [ ] Console: Build `LoginScreen` - shows the welcome screen, takes username/password
- [ ] Console: Build `ChangePasswordScreen` - forced on first login, blocks everything until done
- [ ] Console: Wire up `ApiClient` to make HTTP calls with JWT
- [ ] Console: Build `SessionManager` to hold the logged-in user info in memory
- [ ] Test it manually - log in as admin, confirm token comes back, confirm force-change screen shows

**Commit message:** `feat: implement login and forced password change`

---

### Phase 2 - User Management *(Admin only)*

**Goal:** Admin can create users, view them, reset passwords, deactivate/reactivate.

- [ ] Create User DTOs (CreateUserRequest, UserSummary, ResetPasswordRequest)
- [ ] Add FluentValidation for CreateUser (username unique, email unique, password strength)
- [ ] Implement `UserService`
- [ ] Create `UsersController` with all endpoints (Admin role only)
- [ ] Register UserService in DI
- [ ] Console: Admin menu screen
- [ ] Console: Create User screen
- [ ] Console: View All Users screen with reactivate option
- [ ] Console: Reset Password screen
- [ ] Console: Deactivate User screen
- [ ] Test: create a manager user, create an employee user, deactivate one, reactivate it

**Commit message:** `feat: admin user management (create, view, reset password, deactivate)`

---

### Phase 3 - Employee Management

**Goal:** Admin can manage employees, assign managers, manage skills.

- [ ] Create Employee DTOs
- [ ] Implement `EmployeeService` (view all, update, deactivate - deactivation ends all active allocations)
- [ ] Implement `SkillService` (add, update proficiency, remove)
- [ ] Create `EmployeesController` and `SkillsController`
- [ ] Register services in DI
- [ ] Console: Build console infrastructure first - `ConsoleRenderer` helper for drawing borders and tables, `BaseScreen` abstract class
- [ ] Console: View All Employees screen (with filter option)
- [ ] Console: Deactivate Employee screen (shows active allocations as warning)
- [ ] Console: Assign Manager screen
- [ ] Console: Manage Skills screen
- [ ] Test: deactivate an employee that has allocations, confirm allocations end and user login gets blocked

**Commit message:** `feat: employee management and skill management`

---

### Phase 4 - Project and Milestone Management

**Goal:** Admin can create projects, add milestones, change project status.

- [ ] Create Project DTOs + validators
- [ ] Create Milestone DTOs
- [ ] Implement `ProjectService`
- [ ] Implement `MilestoneService`
- [ ] Create `ProjectsController` and `MilestonesController`
- [ ] Register in DI
- [ ] Console: Create Project screen
- [ ] Console: View All Projects screen
- [ ] Console: Update Project screen
- [ ] Console: Manage Milestones screen (add, update status)
- [ ] Test: create a project, add milestones, update one to DONE, check story points add up

**Commit message:** `feat: project and milestone management`

---

### Phase 5 - Allocation Engine

**Goal:** Manager can allocate employees to projects. System prevents over-allocation (>100%).

- [ ] Create Allocation DTOs + validators
- [ ] Implement `AllocationService` - this is the complex one, need to validate total utilisation
- [ ] Create `AllocationsController`
- [ ] Register in DI
- [ ] Console: Resource Dashboard screen (bench list + active employees)
- [ ] Console: Allocate Resource screen - direct path
- [ ] Console: End Allocation screen
- [ ] Console: Admin View All Allocations screen
- [ ] Test: allocate someone at 50%, then try to allocate again at 60% - should reject. Try 50% - should work.

**Note to self:** The utilisation check needs to look at overlapping date ranges, not just current. I need to be careful with how I write that query.

**Commit message:** `feat: allocation engine with utilisation validation`

---

### Phase 6 - Timesheets

**Goal:** Employee submits weekly timesheets with hours and activity tags. Manager can view team timesheets.

- [ ] Create Timesheet DTOs + validators
- [ ] Implement `TimesheetService` - submit, view history, team view
- [ ] Create `TimesheetsController`
- [ ] Register in DI
- [ ] Console: Submit Timesheet screen (loops through each allocated project)
- [ ] Console: View My Timesheets screen with week detail
- [ ] Console: View My Allocations screen
- [ ] Console: Manager team timesheets screen
- [ ] Add missed timesheet reminder on Employee menu
- [ ] Test: submit for current week, try to submit again for same week (should fail), try to submit for future week (should fail)

**Commit message:** `feat: timesheet submission and history`

---

### Phase 7 - Project Health + Scheduler

**Goal:** Background job runs every few hours to compute project health (ON_TRACK, ATTENTION, AT_RISK) and mark missed timesheets.

- [ ] Implement project health logic (overdue milestones = AT_RISK, etc.)
- [ ] Implement `ProjectHealthScheduler` as `IHostedService`
- [ ] Scheduler marks MISSED timesheets for employees who didn't submit last week
- [ ] Console: My Projects screen for Manager (shows health color coding)
- [ ] Console: Project Detail with risk flags
- [ ] Register scheduler in Program.cs
- [ ] Test: manually set a milestone as overdue, run scheduler, check project health updates

**Note:** I need to look up how `IHostedService` works in .NET, haven't used it before.

**Commit message:** `feat: project health engine and background scheduler`

---

### Phase 8 - AI Integration

**Goal:** Manager can type a natural language requirement and the AI suggests matching employees. AI can also summarize project risk.

- [ ] Implement `GeminiAIService` using Gemini API
- [ ] Implement `GroqAIService` using Groq API
- [ ] Create `AIServiceResolver` - reads provider from DB config, returns the right one
- [ ] Wire AI into allocation flow (AI-assisted search path)
- [ ] Implement skill match logic (build context from DB, send to AI, parse response)
- [ ] Implement risk summary logic (build project context, send to AI, show result)
- [ ] Create `AIController`
- [ ] Register AI services in DI
- [ ] Console: AI-assisted allocation path in AllocateResourceScreen
- [ ] Console: AI Assistant screen (separate from allocation - skill match + risk summary options)
- [ ] Test: make a request, see AI response, confirm disclaimer shows

**Note:** This is the part I'm most nervous about. Need to look at Gemini and Groq API docs. The strategy pattern I'm using here should make it easy to swap providers though.

**Commit message:** `feat: AI skill matching and risk summary with Gemini/Groq support`

---

### Phase 9 - System Configuration

**Goal:** Admin can update LLM API key, switch AI provider, change scheduler interval.

- [ ] Create SystemConfig DTOs
- [ ] Implement `SystemConfigService`
- [ ] Create `SystemConfigController`
- [ ] Register in DI
- [ ] Console: System Configuration screen (Admin only)
- [ ] Test: change LLM provider from Gemini to Groq, confirm AI uses Groq on next call

**Commit message:** `feat: system configuration management`

---

### Phase 10 - Cleanup and Documentation

- [ ] Review all console screens against BRD layout one more time
- [ ] Make sure all validation error messages make sense to the user
- [ ] Write README with setup instructions (how to create the DB, how to run API, how to run console)
- [ ] Add a short doc on SOLID principles with examples from this codebase
- [ ] Add a doc on design patterns used
- [ ] Final manual test - full flow from login to timesheet

**Commit message:** `docs: add README, SOLID and patterns documentation`

---

## Things I Was Unsure About / Learned Along the Way

- I initially put some validation logic in the controller but then moved it to the service layer - controllers should just receive the request and call the service
- The `GenericRepository<T>` pattern took me a while to understand but it saved a lot of code duplication (DRY principle)
- DateOnly vs DateTime - I used `DateOnly` for things like `WeekStartDate`, `FromDate`, `ToDate` because those are actual dates with no time component
- BCrypt automatically salts the password, so I don't need to store a separate salt column
- JWT claims store userId, role, and forcePasswordChange - the console app reads these after login
- For the AI feature, the application layer builds the context (employee skills, allocations etc.) and passes it to the AI. The AI doesn't touch the database directly. This is important for security.

---

## Rough Timeline

| Phase | Estimated Time |
|-------|---------------|
| Phase 0 (Setup) | Done |
| Phase 1 (Auth) | ~2 days |
| Phase 2 (Users) | ~1.5 days |
| Phase 3 (Employees) | ~2 days |
| Phase 4 (Projects) | ~1.5 days |
| Phase 5 (Allocations) | ~2 days |
| Phase 6 (Timesheets) | ~2 days |
| Phase 7 (Scheduler) | ~1.5 days |
| Phase 8 (AI) | ~2 days |
| Phase 9 (Config) | ~1 day |
| Phase 10 (Docs) | ~1 day |
