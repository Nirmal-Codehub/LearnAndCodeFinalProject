# PRM Tool — Change Log & Workflows

> Covers all changes made across Workshop and Milestone 2 phases.

---

## 1. RBAC Schema Extension

### What Changed
Added a Role-Based Access Control model to the existing `PRMToolDb` database — no new database was created.

### Files Changed
| File | Change |
|------|--------|
| `database/05_WorkshopSchema.sql` | New script — adds RBAC tables and seeds permissions |

### New Tables Added
| Table | Purpose |
|-------|---------|
| `Roles` | Master list: Admin, Manager, Employee |
| `Permissions` | 27 atomic actions (e.g. `Projects.Read`, `AI.Use`) |
| `RolePermissions` | Junction table — which role has which permission |
| `Resources` | Person profile linked to a user account |

### Existing Table Modified
```sql
-- Added nullable FK column to Users table
ALTER TABLE Users ADD RoleId INT NULL REFERENCES Roles(Id);
```

### Seed Data
- 3 roles seeded
- 27 BRD-aligned permissions across 8 modules (Users, Resources, Skills, Projects, Milestones, Allocations, Timesheets, AI)
- 47 role-permission assignments (Admin gets all, Manager gets 16, Employee gets 4)

### How to Run
```sql
-- Run in SSMS or sqlcmd against PRMToolDb
-- Script is safe to re-run (all creates are IF NOT EXISTS guarded)
sqlcmd -S ITT-NIRMAL-P -d PRMToolDb -i database/05_WorkshopSchema.sql
```

---

## 2. Admin Password Reset

### Problem
Admin account password was unknown — login returned `{"error":"Unauthorized."}`.

### What Changed
Reset `admin` user's password to `Admin@1234` via direct SQL update.

### How It Was Done
1. Created a temp `dotnet new console` project with `BCrypt.Net-Next` NuGet package
2. Ran the project to generate a BCrypt hash of `Admin@1234`
3. Updated the database directly with the hash

```sql
UPDATE Users
SET PasswordHash = '<bcrypt-hash>',
    ForcePasswordChange = 0,
    UpdatedAt = GETUTCDATE()
WHERE Username = 'admin';
```

**Current credentials:** `admin / Admin@1234`

---

## 3. Console Menus — Workshop Simplification and Restoration

### Phase A — Workshop Simplification
During a live workshop, the 3 role menus were simplified to show only 1 feature each (or none), so the demo stayed focused.

| Menu | Before | After (workshop) |
|------|--------|-----------------|
| Admin | 6 options | 1 option (Create User) |
| Manager | 7 options | Logout only |
| Employee | 4 options | Logout only |

Console title and all "workshop" wording were also removed from every screen.

### Phase B — Milestone 2 Full Restoration
All menus restored to their full feature sets.

### Files Changed
| File | Change |
|------|--------|
| `src/PRM.ConsoleClient/Screens/Menus/AdminMenuScreen.cs` | Restored 6 full options + correct `using` imports |
| `src/PRM.ConsoleClient/Screens/Menus/ManagerMenuScreen.cs` | Restored 7 full options |
| `src/PRM.ConsoleClient/Screens/Menus/EmployeeMenuScreen.cs` | Restored 4 full options |
| `src/PRM.ConsoleClient/Program.cs` | Removed banner bullet points; clean startup |

### Admin Menu (restored)
```
1. Manage Employees
2. Manage Projects
3. Manage Allocations
4. Manage Users
5. System Configuration
6. Logout
```

### Manager Menu (restored)
```
1. View My Team
2. Resource Dashboard
3. Allocate Resource
4. My Projects
5. Team Timesheets
6. AI Assistant
7. Logout
```

### Employee Menu (restored)
```
1. Submit Timesheet
2. View My Timesheets
3. View My Allocations
4. Logout
```

---

## 4. Swagger / API Documentation (Milestone 2)

### What Changed
Added `Scalar.AspNetCore` as the API documentation UI.

### Files Changed
| File | Change |
|------|--------|
| `src/PRM.API/PRM.API.csproj` | Added `Scalar.AspNetCore` v2.16.2 package |
| `src/PRM.API/Program.cs` | Configured OpenAPI document + Scalar UI endpoint |

### Why Scalar (not Swashbuckle)
Swashbuckle is not compatible with .NET 10. The project uses `Microsoft.AspNetCore.OpenApi` (built-in) to generate the spec at `/openapi/v1.json`, and Scalar to render the UI at `/scalar/v1`.

### Code Added to `Program.cs`
```csharp
// OpenAPI spec — sets document metadata
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((doc, ctx, ct) =>
    {
        doc.Info = new()
        {
            Title       = "PRM Tool API",
            Version     = "v1",
            Description = "Project & Resource Management Tool — Milestone 2"
        };
        return Task.CompletedTask;
    });
});

// Scalar UI endpoint
app.MapOpenApi();
app.MapScalarApiReference(opts =>
{
    opts.Title         = "PRM Tool API";
    opts.Theme         = ScalarTheme.Purple;
    opts.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
});
```

### How to Access
1. Start the API: `dotnet run --project src/PRM.API`
2. Open in browser: `http://localhost:5264/scalar/v1`
3. To test authenticated endpoints:
   - Call `POST /api/auth/login` with `{ "username": "admin", "password": "Admin@1234" }`
   - Copy the `token` from the response
   - In Scalar UI → click **Authentication** → **Bearer Token** → paste the token

---

## 5. UML Diagrams

### What Changed
Created `UML_DIAGRAMS.md` with 13 sections of Mermaid diagrams.

### File
| File | Content |
|------|---------|
| `UML_DIAGRAMS.md` | Use Case, ER Diagram (14 tables), Class Diagrams (3 parts), Architecture diagram, BRD permission matrix |

### ER Diagram Tables (14)
`Roles` · `Permissions` · `RolePermissions` · `Users` · `Employees` · `Skills` · `EmployeeSkills` · `Projects` · `Milestones` · `Allocations` · `Timesheets` · `TimesheetEntries` · `ActivityTags` · `SystemConfigurations`

---

## 6. Application Workflow

### Login Flow
```
ConsoleClient starts
    └─► LoginScreen.ShowAsync()
            └─► POST /api/auth/login  { username, password }
                    └─► AuthController → AuthService.LoginAsync()
                            └─► BCrypt.Verify(password, storedHash)
                            └─► JwtService.GenerateToken(user)
                            └─► returns { token, userId, fullName, role, forcePasswordChange }
            └─► SessionManager.SetSession(response)
            └─► ApiClient.SetAuthToken(token)

If ForcePasswordChange == true:
    └─► ChangePasswordScreen.ShowAsync()
            └─► PUT /api/auth/change-password
            └─► SessionManager.ClearForcePasswordChange()

Route to role menu:
    "Admin"    → AdminMenuScreen
    "Manager"  → ManagerMenuScreen
    "Employee" → EmployeeMenuScreen
```

### Create User Flow (Admin)
```
AdminMenuScreen → option 4 (Manage Users)
    └─► ManageUsersScreen
            └─► option 1 (Create User)
                    └─► CreateUserScreen.ShowAsync()
                            └─► POST /api/users  { username, fullName, email, role, password }
                            └─► UsersController → UserService.CreateAsync()
                            └─► BCrypt.Hash(password) → saved to DB
                            └─► ForcePasswordChange = true (user must reset on first login)
```

### Background Scheduler Flow
```
API starts → ProjectHealthScheduler (BackgroundService) registers
    └─► ExecuteAsync() runs every N minutes (from SystemConfigurations.SchedulerIntervalMinutes)
            └─► Fetches all Active projects
            └─► For each project → calculates health score
            └─► Updates Projects.HealthStatus (Green / Yellow / Red)
            └─► Logs run to console
```

---

## 7. Employee Role — API Authorization Fix (Milestone 2)

### Problem
Employee-role users could not use any of their 3 screens because two controllers blocked all Employee tokens at the class level.

| Endpoint | Used by | Error before fix |
|----------|---------|-----------------|
| `GET /api/employees/me` | SubmitTimesheetScreen, ViewMyAllocationsScreen | 403 Forbidden |
| `GET /api/allocations/employee/{id}` | SubmitTimesheetScreen, ViewMyAllocationsScreen | 403 Forbidden |

### Root Cause
Both controllers had `[Authorize(Roles = "Admin,Manager")]` at the class level.  
In ASP.NET Core, class-level `[Authorize]` attributes apply to every method — there is no method-level override via a second `[Authorize]`. This silently blocked Employees even on endpoints that should be accessible.

### Fix Applied

**`src/PRM.API/Controllers/EmployeesController.cs`**
- Class attribute changed: `[Authorize(Roles = "Admin,Manager")]` → `[Authorize]`
- `GetMe()` now accessible by all authenticated roles (Admin, Manager, Employee)
- `GetAll()`, `GetDetail()`, all skill endpoints individually decorated `[Authorize(Roles = "Admin,Manager")]`

**`src/PRM.API/Controllers/AllocationsController.cs`**
- Class attribute changed: `[Authorize(Roles = "Admin,Manager")]` → `[Authorize]`
- `IEmployeeService` added to constructor injection
- `GetByEmployee()` decorated `[Authorize(Roles = "Admin,Manager,Employee")]` with Employee scope guard:
  ```csharp
  if (User.IsInRole("Employee"))
  {
      var emp = await _employeeService.GetByUserIdAsync(userId);
      if (emp?.Id != employeeId) return Forbid();
  }
  ```
- `GetByProject()`, `Create()`, `EndAllocation()` individually decorated `[Authorize(Roles = "Admin,Manager")]`

### BRD Alignment After Fix
| Feature | Screen | API Call | Roles Allowed |
|---------|--------|----------|--------------|
| View my employee profile | SubmitTimesheetScreen, ViewMyAllocationsScreen | `GET /api/employees/me` | All authenticated |
| View my allocations | ViewMyAllocationsScreen | `GET /api/allocations/employee/{id}` | Admin, Manager, Employee (own only) |
| Submit timesheet | SubmitTimesheetScreen | `POST /api/timesheets` | Employee |
| View my timesheets | ViewMyTimesheetsScreen | `GET /api/timesheets` | Employee |
| View timesheet detail | ViewMyTimesheetsScreen | `GET /api/timesheets/{id}` | All authenticated (scoped in service) |

---

## 8. How to Run the Full Application

```powershell
# Terminal 1 — Start the API
cd c:\LandCFinalProject\LearnAndCodeFinalProject
dotnet run --project src/PRM.API

# Terminal 2 — Start the Console Client
dotnet run --project src/PRM.ConsoleClient
```

API base URL: `http://localhost:5264`
Scalar docs: `http://localhost:5264/scalar/v1`
OpenAPI spec: `http://localhost:5264/openapi/v1.json`

---

## 8. Quick Test (curl)

```powershell
# Login
$body = '{"username":"admin","password":"Admin@1234"}'
$response = Invoke-RestMethod -Uri "http://localhost:5264/api/auth/login" `
    -Method POST -ContentType "application/json" -Body $body
$token = $response.token

# Call a protected endpoint
Invoke-RestMethod -Uri "http://localhost:5264/api/users" `
    -Headers @{ Authorization = "Bearer $token" }
```
