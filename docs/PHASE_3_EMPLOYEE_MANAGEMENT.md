# Phase 3 - Employee Management Implementation

## What I Built

Phase 3 adds employee profile management and skill tracking. After this phase:
- Admin can create an employee profile linked to an existing user account
- Admin can view all employees with optional filters (status, department)
- Admin can view full employee details including skills and active allocations
- Admin can update an employee's display name and department
- Admin can deactivate an employee profile (separate from deactivating the login account)
- Admin can manage an employee's skill set (add, update proficiency, remove)
- Admin can assign a manager to an employee
- Manager can view their own team (employees where they are the assigned manager)

---

## Files Created / Updated

### Domain Layer (`src/PRM.Domain/`)

| File | What changed |
|------|-------------|
| `Interfaces/Repositories/ISkillRepository.cs` | Added `AddEmployeeSkillAsync`, `UpdateEmployeeSkillAsync`, `RemoveEmployeeSkillAsync` |
| `Common/Interfaces/Services/IEmployeeService.cs` | Added `CreateEmployeeAsync`, updated `AssignManagerAsync` signature, added `ManagerName` to summary and detail records, added `CreateEmployeeRequest` and `AssignManagerRequest` records |
| `Common/Interfaces/Services/ISkillService.cs` | Added `UpdateProficiencyRequest` record |

### Infrastructure Layer (`src/PRM.Infrastructure/`)

| File | What changed |
|------|-------------|
| `Persistence/Repositories/SkillRepository.cs` | Implemented the 3 new EmployeeSkill mutation methods |
| `Persistence/Repositories/EmployeeRepository.cs` | Added `.Include(e => e.Manager)` to filtered, by-manager, and detail queries so manager name is returned |

### Application Layer (`src/PRM.Application/`)

| File | What it does |
|------|-------------|
| `Features/Employees/EmployeeService.cs` | Business logic for all employee CRUD and manager assignment |
| `Features/Employees/SkillService.cs` | Business logic for add / update proficiency / remove skills |
| `Features/Employees/Validators/CreateEmployeeRequestValidator.cs` | Validates UserId > 0 and Department required |
| `Features/Employees/Validators/UpdateEmployeeRequestValidator.cs` | At least one field provided, max lengths |
| `Features/Employees/Validators/AddSkillRequestValidator.cs` | Validates skill name, category, and proficiency level |
| `DependencyInjection.cs` | Registers `IEmployeeService` and `ISkillService` |

### API Layer (`src/PRM.API/`)

| File | What it does |
|------|-------------|
| `Controllers/EmployeesController.cs` | Employees + nested skills endpoints |

### Console Client (`src/PRM.ConsoleClient/`)

| File | What it does |
|------|-------------|
| `Models/EmployeeSummaryModel.cs` | List view model |
| `Models/EmployeeDetailModel.cs` | Detail view model — also contains `SkillInfoModel`, `AllocationInfoModel`, `EmployeeSkillSummaryModel` |
| `Screens/Admin/Employees/ManageEmployeesScreen.cs` | Sub-menu with 7 options |
| `Screens/Admin/Employees/CreateEmployeeScreen.cs` | Link a user → enter department → create profile |
| `Screens/Admin/Employees/ViewAllEmployeesScreen.cs` | Table with optional status/department filter |
| `Screens/Admin/Employees/ViewEmployeeDetailScreen.cs` | Full detail view including skills and allocations |
| `Screens/Admin/Employees/UpdateEmployeeScreen.cs` | Shows current values, enter new ones |
| `Screens/Admin/Employees/ManageEmployeeSkillsScreen.cs` | Add / update proficiency / remove skills inline |
| `Screens/Admin/Employees/AssignManagerScreen.cs` | Shows manager list, assign to employee |
| `Screens/Menus/AdminMenuScreen.cs` | Option 1 now opens Manage Employees |
| `Screens/Menus/ManagerMenuScreen.cs` | Option 1 now shows View My Team (live data) |

---

## API Endpoints

Admin and Manager can call `GET /api/employees` (Admin = all, Manager = their team).
All other employee endpoints are Admin only. Skills endpoints allow both Admin and Manager.

| Method | URL | Auth | What it does |
|--------|-----|------|-------------|
| GET | `/api/employees` | Admin+Manager | Admin gets all; Manager gets their team |
| GET | `/api/employees/{id}` | Admin+Manager | Full employee detail |
| POST | `/api/employees` | Admin | Create employee profile |
| PUT | `/api/employees/{id}` | Admin | Update name/department |
| PUT | `/api/employees/{id}/deactivate` | Admin | Deactivate employee profile |
| PUT | `/api/employees/{id}/assign-manager` | Admin | Assign a manager |
| GET | `/api/employees/{id}/skills` | Admin+Manager | List employee skills |
| POST | `/api/employees/{id}/skills` | Admin+Manager | Add a skill |
| PUT | `/api/employees/{id}/skills/{skillId}` | Admin+Manager | Update proficiency |
| DELETE | `/api/employees/{id}/skills/{skillId}` | Admin+Manager | Remove a skill |

### Create employee example
```json
POST http://localhost:5264/api/employees
Authorization: Bearer <admin_token>
Content-Type: application/json

{ "userId": 2, "department": "Engineering" }
```

### Add skill example
```json
POST http://localhost:5264/api/employees/1/skills
Authorization: Bearer <admin_token>
Content-Type: application/json

{ "skillName": "C#", "category": "Backend", "proficiencyLevel": "Intermediate" }
```

### Assign manager example
```json
PUT http://localhost:5264/api/employees/1/assign-manager
Authorization: Bearer <admin_token>
Content-Type: application/json

{ "managerUserId": 3 }
```

---

## Business Rules

- **Employee profile linked to a unique user** — one profile per user, server returns 400 for duplicates
- **Employee profile FullName = User.FullName at creation time** — admin can update it later
- **New employee status = Bench** — changes to Allocated when given a project allocation in Phase 5
- **Skill auto-created if new** — if the skill name+category combo doesn't exist yet, it's created globally
- **Duplicate skill check** — can't add the same skill twice to the same employee
- **Valid categories** — Backend, Frontend, DevOps, QA, Other
- **Valid proficiency levels** — Beginner, Intermediate, Advanced
- **Manager must have Manager or Admin role** — service rejects assignment otherwise
- **Utilisation = 0 for now** — will be calculated properly in Phase 5 (allocations)

---

## How to Test It

### Step 1: Prerequisites
You need at least one user with role "Employee" in the system (created in Phase 2).

### Step 2: Create an employee profile
- Admin → Manage Employees → **1 Create Employee Profile**
- Enter User ID or username of an Employee-role user
- Enter department: `Engineering`
- Press `S` to save
- Expected: "Employee profile created for..."

### Test — duplicate profile (should fail)
- Try creating another profile for the same user
- Expected: "already has an employee profile"

### Step 3: View all employees
- Option 2 (View All Employees)
- Press Enter for both filters (no filter)
- Expected: Table showing the employee

### Step 4: Add skills
- Option 5 (Manage Employee Skills)
- Enter Employee ID
- Press `A` to add
- Skill: `C#`, Category: `1` (Backend), Proficiency: `2` (Intermediate)
- Expected: "Skill 'C#' added successfully."
- Add another: `ASP.NET Core`, Backend, Intermediate

### Step 5: View employee detail
- Option 3 → enter employee ID
- Expected: Detail including skills list and "No active allocations" (until Phase 5)

### Step 6: Update proficiency
- Option 5 → `U` → enter Skill ID → choose `3` (Advanced)
- Expected: "Proficiency updated successfully."

### Step 7: Assign a manager
- Need a Manager-role user first — create one in Phase 2 if you haven't
- Option 6 → enter Employee ID → enter Manager User ID
- Expected: Manager assigned

### Step 8: Manager — View My Team
- Log out, log in as the Manager user
- Expected: Manager menu option 1 shows the team member

### Step 9: Update employee info
- As Admin → Option 4 → enter Employee ID
- Change department to `Backend Engineering`
- Expected: "updated successfully"

---

## Once You're Happy with Testing

```powershell
# Step 1 - Create feature branch
git checkout -b feature/phase-3-employee-management

# Step 2 - Stage all changes
git add src/PRM.Domain/Interfaces/Repositories/ISkillRepository.cs
git add src/PRM.Domain/Common/
git add src/PRM.Application/Common/Interfaces/Services/IEmployeeService.cs
git add src/PRM.Application/Common/Interfaces/Services/ISkillService.cs
git add src/PRM.Application/Features/Employees/
git add src/PRM.Application/DependencyInjection.cs
git add src/PRM.Infrastructure/Persistence/Repositories/SkillRepository.cs
git add src/PRM.Infrastructure/Persistence/Repositories/EmployeeRepository.cs
git add src/PRM.API/Controllers/EmployeesController.cs
git add src/PRM.ConsoleClient/Models/EmployeeSummaryModel.cs
git add src/PRM.ConsoleClient/Models/EmployeeDetailModel.cs
git add src/PRM.ConsoleClient/Screens/Admin/Employees/
git add src/PRM.ConsoleClient/Screens/Menus/AdminMenuScreen.cs
git add src/PRM.ConsoleClient/Screens/Menus/ManagerMenuScreen.cs
git add docs/PHASE_3_EMPLOYEE_MANAGEMENT.md

# Step 3 - Commit
git commit -m "feat: employee management and skill tracking"

# Step 4 - Push
git push origin feature/phase-3-employee-management
```
