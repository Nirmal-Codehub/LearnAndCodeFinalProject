# Phase 4 - Project Management Implementation

## What I Built

Phase 4 adds full project and milestone management. After this phase:
- Admin can create, view, update projects
- Admin and Manager can view project details (milestones, allocations, risk flags)
- Admin and Manager can add milestones and update milestone status
- Manager can view their own projects and manage milestones on them
- Risk flags are automatically generated (overdue milestones, deadline approaching, health status)
- Enums now serialize as readable strings in JSON (e.g. "Active" instead of 2)

---

## Files Created / Updated

### Domain Layer (`src/PRM.Domain/`)

| File | What changed |
|------|-------------|
| `Interfaces/Repositories/IProjectRepository.cs` | Added `GetAllWithMilestonesAsync` for the list-all query |
| `Common/Interfaces/Services/IProjectService.cs` | Updated `ProjectDetail` with full fields; added `ProjectAllocationInfo`, `UpdateHealthRequest` records; `UpdateProjectRequest` now includes `Health` |

### Infrastructure Layer (`src/PRM.Infrastructure/`)

| File | What changed |
|------|-------------|
| `Persistence/Repositories/ProjectRepository.cs` | Implemented `GetAllWithMilestonesAsync` — includes Manager + Milestones |

### Application Layer (`src/PRM.Application/`)

| File | What it does |
|------|-------------|
| `Features/Projects/ProjectService.cs` | All 6 project service methods + risk flag calculation |
| `Features/Projects/MilestoneService.cs` | 3 milestone service methods |
| `Features/Projects/Validators/CreateProjectRequestValidator.cs` | Validates name, dates, managerId, story points |
| `Features/Projects/Validators/UpdateProjectRequestValidator.cs` | Same rules as create |
| `Features/Projects/Validators/AddMilestoneRequestValidator.cs` | Validates title and story points |
| `DependencyInjection.cs` | Registers `IProjectService` and `IMilestoneService` |

### API Layer (`src/PRM.API/`)

| File | What changed |
|------|-------------|
| `Program.cs` | Added `JsonStringEnumConverter` so enums serialize as strings (e.g. "Active", "OnTrack") |
| `Controllers/ProjectsController.cs` | Projects CRUD + nested milestones endpoints |

### Console Client (`src/PRM.ConsoleClient/`)

| File | What it does |
|------|-------------|
| `Models/ProjectSummaryModel.cs` | List view model |
| `Models/ProjectDetailModel.cs` | Detail view model — also contains `MilestoneSummaryModel`, `ProjectAllocationInfoModel`, `RiskFlagModel` |
| `Screens/Admin/Projects/ManageProjectsScreen.cs` | Sub-menu with 6 options |
| `Screens/Admin/Projects/CreateProjectScreen.cs` | Create a new project |
| `Screens/Admin/Projects/ViewAllProjectsScreen.cs` | Table with health color coding |
| `Screens/Admin/Projects/ViewProjectDetailScreen.cs` | Full detail with milestones, allocations, risk flags |
| `Screens/Admin/Projects/UpdateProjectScreen.cs` | Shows current values, enter new ones |
| `Screens/Admin/Projects/ManageMilestonesScreen.cs` | Add milestones + update status |
| `Screens/Manager/MyProjectsScreen.cs` | Manager view: project list + detail + milestones |
| `Screens/Menus/AdminMenuScreen.cs` | Option 2 now opens Manage Projects |
| `Screens/Menus/ManagerMenuScreen.cs` | Option 4 now opens My Projects |

---

## API Endpoints

Admin and Manager can call most endpoints. Create and Update project are Admin-only.

| Method | URL | Auth | What it does |
|--------|-----|------|-------------|
| GET | `/api/projects` | Admin+Manager | Admin gets all; Manager gets their own |
| GET | `/api/projects/{id}` | Admin+Manager | Full project detail with milestones + risk flags |
| POST | `/api/projects` | Admin | Create a new project |
| PUT | `/api/projects/{id}` | Admin | Update project info |
| PUT | `/api/projects/{id}/health` | Admin+Manager | Update project health status only |
| GET | `/api/projects/{id}/milestones` | Admin+Manager | List milestones for a project |
| POST | `/api/projects/{id}/milestones` | Admin+Manager | Add a milestone |
| PUT | `/api/projects/{id}/milestones/{milestoneId}` | Admin+Manager | Update milestone status |

### Create project example
```json
POST http://localhost:5264/api/projects
Authorization: Bearer <admin_token>
Content-Type: application/json

{
  "name": "Alpha Platform",
  "description": "Modernise the legacy system",
  "startDate": "2025-06-01",
  "endDate": "2025-12-31",
  "status": "Active",
  "managerId": 3,
  "totalStoryPoints": 50
}
```

### Add milestone example
```json
POST http://localhost:5264/api/projects/1/milestones
Authorization: Bearer <admin_token>
Content-Type: application/json

{ "title": "Backend API complete", "dueDate": "2025-09-30", "storyPoints": 20 }
```

### Update milestone status example
```json
PUT http://localhost:5264/api/projects/1/milestones/1
Authorization: Bearer <admin_token>
Content-Type: application/json

{ "status": "InProgress" }
```

---

## Business Rules

- **Manager must have Manager or Admin role** — server rejects otherwise
- **End date must be after start date** — validated in both service and controller
- **New projects get Health = OnTrack** — automatically set on creation
- **CompletedStoryPoints** = sum of story points for milestones with Status = Done
- **Risk flags are auto-generated:**
  - Overdue milestones (past due date, not Done) → warning (critical if 2+)
  - Project deadline within 14 days (not completed) → warning
  - Deadline already passed → critical flag
  - Health = AtRisk → critical flag
  - Health = Attention → warning flag
- **Enum values in JSON** — use string names, not numbers:
  - Status: `"Planned"`, `"Active"`, `"OnHold"`, `"Completed"`
  - Health: `"OnTrack"`, `"Attention"`, `"AtRisk"`
  - Milestone Status: `"NotStarted"`, `"InProgress"`, `"Done"`

---

## How to Test It

### Prerequisites
You need at least one Manager-role user in the system (from Phase 2).

### Step 1: Create a project (as Admin)
- Admin Panel → **2. Manage Projects** → **1. Create Project**
- Name: `Alpha Platform`
- Description: `First major platform project`
- Start Date: `01-06-2025`
- End Date: `31-12-2025`
- Status: `2` (Active)
- Total Story Points: `50`
- Manager: enter the username of your Manager-role user
- Press `S` to save
- Expected: "Project 'Alpha Platform' created successfully!"

### Step 2: View all projects
- Option **2. View All Projects**
- Expected: Table showing the project with green "OnTrack" health indicator

### Step 3: Add milestones
- Option **5. Manage Milestones**
- Enter Project ID (from the list)
- Press `A` to add
- Title: `Backend API complete`, Due: `30-09-2025`, SP: `20`
- Press `A` again, add: `Frontend complete`, Due: `30-11-2025`, SP: `25`
- Expected: Both milestones appear in the table

### Step 4: View project detail
- Option **3. View Project Details** → enter Project ID
- Expected: Full detail including milestones table (both showing "NotStarted")
- Risk flags: none yet (project is on track)

### Step 5: Update milestone status
- Option **5. Manage Milestones** → enter Project ID
- Press `U` → enter the first milestone's ID → choose `3` (Done)
- Expected: "Milestone status updated successfully."
- Go back to View Detail → CompletedStoryPoints shows 20/50

### Step 6: Test risk flag (set past due date milestone)
- Add a milestone with a past due date (e.g. `01-01-2025`)
- Go to View Project Detail → should show a yellow/red risk flag for overdue milestone

### Step 7: Update project
- Option **4. Update Project Info** → enter Project ID
- Change Health to `2` (Attention)
- Press `S` to save
- Expected: "Project updated successfully."
- View Detail again → Health now shows yellow "Attention"

### Step 8: Manager — My Projects
- Log out, log in as the Manager user
- Manager Menu → **4. My Projects**
- Expected: Table showing "Alpha Platform" (their project)
- Press `V` → enter Project ID → see full detail
- Press `M` → manage milestones for the project

---

## Once You're Happy with Testing

```powershell
# Step 1 - Create feature branch
git checkout -b feature/phase-4-project-management

# Step 2 - Stage all changes
git add src/PRM.Domain/Interfaces/Repositories/IProjectRepository.cs
git add src/PRM.Domain/Common/Interfaces/Services/IProjectService.cs
git add src/PRM.Application/Features/Projects/
git add src/PRM.Application/DependencyInjection.cs
git add src/PRM.Infrastructure/Persistence/Repositories/ProjectRepository.cs
git add src/PRM.API/Program.cs
git add src/PRM.API/Controllers/ProjectsController.cs
git add src/PRM.ConsoleClient/Models/ProjectSummaryModel.cs
git add src/PRM.ConsoleClient/Models/ProjectDetailModel.cs
git add src/PRM.ConsoleClient/Screens/Admin/Projects/
git add src/PRM.ConsoleClient/Screens/Manager/
git add src/PRM.ConsoleClient/Screens/Menus/AdminMenuScreen.cs
git add src/PRM.ConsoleClient/Screens/Menus/ManagerMenuScreen.cs
git add docs/PHASE_4_PROJECT_MANAGEMENT.md

# Step 3 - Commit
git commit -m "feat: project management and milestone tracking"

# Step 4 - Push
git push origin feature/phase-4-project-management
```
