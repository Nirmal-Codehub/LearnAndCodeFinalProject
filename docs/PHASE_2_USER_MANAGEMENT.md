# Phase 2 - User Management Implementation

## What I Built

Phase 2 adds Admin-only user account management. After this phase:
- Admin can create new user accounts (with a temporary password)
- Admin can view all users with their roles and active/inactive status
- Admin can reset any user's password (sets ForcePasswordChange so they change it on next login)
- Admin can deactivate a user (they can no longer log in, but data is preserved)
- Admin can reactivate a deactivated user from the View All Users screen
- Non-admin users cannot call any of these endpoints (API returns 403 Forbidden)

---

## Files Created / Updated

### Application Layer (`src/PRM.Application/`)

| File | What it does |
|------|-------------|
| `Common/Interfaces/Services/IUserService.cs` | Updated — added `FindByUsernameOrIdAsync` method and `ResetPasswordRequest` record |
| `Features/Users/UserService.cs` | Business logic — create, list, find, reset password, deactivate, reactivate |
| `Features/Users/Validators/CreateUserRequestValidator.cs` | FluentValidation — full name, email, username format, password rules, valid role |
| `Features/Users/Validators/ResetPasswordRequestValidator.cs` | FluentValidation — password strength rules |
| `DependencyInjection.cs` | Updated — registers `UserService` |

### API Layer (`src/PRM.API/`)

| File | What it does |
|------|-------------|
| `Controllers/UsersController.cs` | All user management endpoints — locked to Admin role |

### Console Client (`src/PRM.ConsoleClient/`)

| File | What it does |
|------|-------------|
| `Models/UserSummaryModel.cs` | Console-side model that maps to the API's user response |
| `Screens/Admin/ManageUsersScreen.cs` | Sub-menu: Create / View / Reset Password / Deactivate |
| `Screens/Admin/CreateUserScreen.cs` | Form to create a new user account |
| `Screens/Admin/ViewAllUsersScreen.cs` | Table view of all users + inline reactivate flow |
| `Screens/Admin/ResetPasswordScreen.cs` | Find user by username or ID, then set new temp password |
| `Screens/Admin/DeactivateUserScreen.cs` | Find user by username or ID, then confirm deactivation |
| `Screens/Menus/AdminMenuScreen.cs` | Updated — option 4 now navigates to ManageUsersScreen |

---

## API Endpoints

All endpoints require `Authorization: Bearer <token>` and the token must belong to an **Admin** user.

| Method | URL | What it does |
|--------|-----|-------------|
| GET | `/api/users` | List all users (sorted by username) |
| GET | `/api/users/{idOrUsername}` | Find a user by their numeric ID or their username |
| POST | `/api/users` | Create a new user account |
| PUT | `/api/users/{id}/reset-password` | Set a new temporary password (user must change on next login) |
| PUT | `/api/users/{id}/deactivate` | Deactivate a user account |
| PUT | `/api/users/{id}/reactivate` | Reactivate a deactivated account |

### Create user request example
```json
POST http://localhost:5264/api/users
Authorization: Bearer <admin_token>
Content-Type: application/json

{
  "fullName": "Ravi Kumar",
  "email": "ravi.kumar@company.com",
  "username": "ravi.kumar",
  "temporaryPassword": "TempPass@1",
  "role": "Employee"
}
```

### Reset password request example
```json
PUT http://localhost:5264/api/users/2/reset-password
Authorization: Bearer <admin_token>
Content-Type: application/json

{
  "newTemporaryPassword": "Reset@1234"
}
```

---

## Business Rules

- **Username must be unique** — server returns 400 if taken
- **Email must be unique** — server returns 400 if already registered
- **Valid roles** — only `Admin`, `Manager`, or `Employee` are accepted
- **New users always get ForcePasswordChange = true** — they must set a new password on first login
- **Reset password also sets ForcePasswordChange = true** — user must change it next time they log in
- **Cannot deactivate an already deactivated user** — server returns 400
- **Cannot reactivate an already active user** — server returns 400
- **Deactivating does not delete data** — the account can be reactivated later

---

## Password Rules

Same rules as Phase 1 change-password, enforced by `ResetPasswordRequestValidator`:
- Minimum 8 characters
- At least one uppercase letter
- At least one number

---

## How the Console Flow Works

```
Admin Menu
  │
  └─► Option 4: Manage Users
            │
            ├── 1. Create User Account
            │       Enter Full Name, Email, Username, Temp Password, Role (1/2/3)
            │       [S] Save → API call → success message
            │
            ├── 2. View All Users
            │       Table of all users with Active/Inactive status
            │       Counts at the bottom
            │       [R] Reactivate → enter User ID → confirm → API call
            │
            ├── 3. Reset User Password
            │       Enter username or user ID → user details shown
            │       Enter new temp password (masked input)
            │       [S] Save → API call → success message
            │
            ├── 4. Deactivate User
            │       Enter username or user ID → user details shown
            │       Confirm [Y] → API call → success message
            │
            └── 5. Back → returns to Admin Menu
```

---

## How to Test It

### Step 1: Run the API
```
cd src/PRM.API
dotnet run
```

### Step 2: Run the Console Client
```
cd src/PRM.ConsoleClient
dotnet run
```

### Step 3: Log in as Admin and go to Manage Users

Login with your admin credentials → Admin Panel → option **4 Manage Users**.

### Test 1 — Create a new user
- Choose option 1 (Create User Account)
- Full Name: `Ravi Kumar`
- Email: `ravi.kumar@company.com`
- Username: `ravi.kumar`
- Temp Password: `TempPass@1`
- Role: `3` (Employee)
- Press `S` to save
- Expected: "User 'ravi.kumar' created successfully!"

### Test 2 — Try duplicate username (should fail)
- Create another user with username `ravi.kumar`
- Expected: "Username 'ravi.kumar' is already taken."

### Test 3 — View all users
- Choose option 2 (View All Users)
- Expected: Table showing admin + ravi.kumar, counts

### Test 4 — Reset a user's password
- Choose option 3 (Reset User Password)
- Enter `ravi.kumar` or their User ID
- Expected: User details shown
- Enter new temp password: `NewTemp@99`
- Press `S` to save
- Expected: "Password reset successfully."

### Test 5 — Log in as the new user
- Log out and log in as `ravi.kumar / TempPass@1`
- Expected: Forced password change screen appears

### Test 6 — Deactivate a user
- Log back in as admin → Manage Users → option 4
- Enter `ravi.kumar`
- Confirm with `Y`
- Expected: "ravi.kumar has been deactivated."

### Test 7 — Try to log in as deactivated user
- Try logging in as `ravi.kumar`
- Expected: "Your account has been deactivated. Please contact the Admin."

### Test 8 — Reactivate a user
- Admin → Manage Users → View All Users → `R`
- Enter the ID of ravi.kumar
- Confirm with `Y`
- Expected: "'Ravi Kumar' has been reactivated successfully."

### Test 9 — API directly (Non-admin should get 403)
```powershell
# First log in as a Manager or Employee (if you have one) and grab their token
# Then try to call /api/users — should get 403 Forbidden
curl http://localhost:5264/api/users -H "Authorization: Bearer <non_admin_token>"
```

---

## Once You're Happy with Testing

```powershell
# Step 1 - Create and switch to the feature branch
git checkout -b feature/phase-2-user-management

# Step 2 - Stage all changes
git add src/PRM.Application/Common/Interfaces/Services/IUserService.cs
git add src/PRM.Application/Features/Users/
git add src/PRM.Application/DependencyInjection.cs
git add src/PRM.API/Controllers/UsersController.cs
git add src/PRM.ConsoleClient/Models/UserSummaryModel.cs
git add src/PRM.ConsoleClient/Screens/Admin/
git add src/PRM.ConsoleClient/Screens/Menus/AdminMenuScreen.cs
git add docs/PHASE_2_USER_MANAGEMENT.md

# Step 3 - Commit
git commit -m "feat: admin user management"

# Step 4 - Push to remote
git push origin feature/phase-2-user-management
```
