# Phase 1 - Authentication Implementation

## What I Built

Phase 1 implements the full login flow end-to-end — from the console screen to the API to the database and back. After this phase:
- Any user can log in with their username and password
- If it's their first login (ForcePasswordChange = true), they're forced to set a new password before they can do anything else
- The console shows the correct menu based on the user's role (Admin / Manager / Employee)
- The JWT token is automatically sent on every API call after login

---

## Files Created

### Application Layer (`src/PRM.Application/`)

| File | What it does |
|------|-------------|
| `Features/Auth/DTOs/LoginRequest.cs` | Request body for login — username + password |
| `Features/Auth/DTOs/LoginResponse.cs` | Response from login — token, userId, fullName, role, forcePasswordChange |
| `Features/Auth/DTOs/ChangePasswordRequest.cs` | Request body for changing password — newPassword + confirmPassword |
| `Features/Auth/Validators/LoginRequestValidator.cs` | FluentValidation — checks username and password are not empty |
| `Features/Auth/Validators/ChangePasswordRequestValidator.cs` | FluentValidation — min 8 chars, 1 uppercase, 1 number, passwords must match |
| `Features/Auth/AuthService.cs` | Business logic — checks credentials, generates JWT, updates password |
| `DependencyInjection.cs` | Updated — registers `AuthService` with the DI container |

### API Layer (`src/PRM.API/`)

| File | What it does |
|------|-------------|
| `Controllers/AuthController.cs` | Two endpoints: `POST /api/auth/login` and `POST /api/auth/change-password` |

### Console Client (`src/PRM.ConsoleClient/`)

| File | What it does |
|------|-------------|
| `Models/ApiResponse.cs` | Generic wrapper for API responses — holds data or error message |
| `Models/LoginResponseModel.cs` | Console-side login response model (mirrors API response shape) |
| `Infrastructure/ApiClient.cs` | Static HTTP client — all API calls go through here. Adds Bearer token automatically |
| `Infrastructure/SessionManager.cs` | Holds the logged-in user's info in memory (token, userId, fullName, role, forcePasswordChange) |
| `Infrastructure/ConsoleHelper.cs` | Draws UI elements — box headers, dividers, coloured messages, password masking |
| `Screens/BaseScreen.cs` | Abstract base class — provides the `Wait()` helper to all screens |
| `Screens/Auth/LoginScreen.cs` | First screen the user sees — login form, calls the API |
| `Screens/Auth/ChangePasswordScreen.cs` | Forced password change screen — can't be skipped |
| `Screens/Menus/AdminMenuScreen.cs` | Admin main menu (placeholder options for now, Logout works) |
| `Screens/Menus/ManagerMenuScreen.cs` | Manager main menu (placeholder, Logout works) |
| `Screens/Menus/EmployeeMenuScreen.cs` | Employee main menu (placeholder, Logout works) |
| `Program.cs` | Updated — controls the full screen flow (Login → ForceChange? → Menu → Logout loop) |

---

## API Endpoints

| Method | URL | Auth required | What it does |
|--------|-----|---------------|-------------|
| POST | `/api/auth/login` | No | Validates credentials, returns JWT token |
| POST | `/api/auth/change-password` | Yes (Bearer token) | Changes password, sets ForcePasswordChange = false |

### Login request example
```json
POST http://localhost:5264/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin@1234"
}
```

### Login response example
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "userId": 1,
  "fullName": "System Administrator",
  "role": "Admin",
  "forcePasswordChange": true
}
```

### Change password request example
```json
POST http://localhost:5264/api/auth/change-password
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
Content-Type: application/json

{
  "newPassword": "NewPass@123",
  "confirmPassword": "NewPass@123"
}
```

---

## Password Rules

These are enforced by `ChangePasswordRequestValidator` and also checked on the console client side before making the API call:

- Minimum 8 characters
- At least one uppercase letter
- At least one number
- New password and confirm password must match

---

## How the Console Flow Works

```
Program.cs starts
  │
  └─► LoginScreen.ShowAsync()
        │
        ├── Option 2: Exit → app closes
        │
        └── Option 1: Login
              │
              ├── API call fails: show error, back to Login screen
              │
              └── API call succeeds: SessionManager populated, token stored
                    │
                    ├── ForcePasswordChange = true → ChangePasswordScreen
                    │       └── after change: ForcePasswordChange = false in session
                    │
                    └── Route by Role:
                          Admin    → AdminMenuScreen  (loop until Logout)
                          Manager  → ManagerMenuScreen (loop until Logout)
                          Employee → EmployeeMenuScreen (loop until Logout)
                          │
                          └── Logout → SessionManager.Clear() → back to LoginScreen
```

---

## How to Test It

### Step 1: Run the API

Open Terminal 1:
```
cd src/PRM.API
dotnet run
```

Wait until you see: `Now listening on: http://localhost:5264`

### Step 2: Run the Console Client

Open Terminal 2:
```
cd src/PRM.ConsoleClient
dotnet run
```

### Step 3: Test Login

**Test 1 — Wrong password (should show error):**
- Username: `admin`
- Password: `wrongpassword`
- Expected: "Invalid username or password." error

**Test 2 — Correct login (should force password change):**
- Username: `admin`
- Password: `Admin@1234`
- Expected: Welcome message then ChangePasswordScreen appears

**Test 3 — Forced password change (must set new password):**
- Try a weak password like `abc` — should fail validation before hitting the API
- Try `abc12345` — no uppercase, should fail
- Try `Abcdefgh` — no number, should fail
- Try `NewPass@1` with confirm = `Different@1` — should fail with "Passwords do not match"
- Try `NewPass@123` confirmed — should succeed and proceed to Admin menu

**Test 4 — Log in again with new password:**
- Username: `admin`
- Password: `NewPass@123` (or whatever you set)
- Expected: Goes straight to Admin menu, no force change screen

**Test 5 — Logout:**
- From the Admin menu, choose option 6
- Expected: Returns to the Login screen

### Step 4: Test API directly (optional — using curl or Postman)

```powershell
# Login
curl -X POST http://localhost:5264/api/auth/login `
  -H "Content-Type: application/json" `
  -d '{"username":"admin","password":"Admin@1234"}'
```

```powershell
# Change password (replace TOKEN with the token from login response)
curl -X POST http://localhost:5264/api/auth/change-password `
  -H "Content-Type: application/json" `
  -H "Authorization: Bearer TOKEN" `
  -d '{"newPassword":"NewPass@123","confirmPassword":"NewPass@123"}'
```

---

## Once You're Happy with Testing

Run these commands to commit and push this phase:

```powershell
# Step 1 - Create and switch to the feature branch
git checkout -b feature/phase-1-auth

# Step 2 - Stage all the new files
git add src/PRM.Application/Features/Auth/
git add src/PRM.Application/DependencyInjection.cs
git add src/PRM.API/Controllers/AuthController.cs
git add src/PRM.ConsoleClient/
git add docs/PHASE_1_AUTH.md

# Step 3 - Commit
git commit -m "feat: implement login and forced password change"

# Step 4 - Push to remote
git push origin feature/phase-1-auth
```

---

## Things to Note

- The default admin login is `admin / Admin@1234` — you'll be forced to change it on first login
- The API URL is hardcoded in `ApiClient.cs` as `http://localhost:5264` — change it there if your API runs on a different port
- The JWT token is stored in `SessionManager.Token` (memory only, gone when console closes)
- If the API is not running when you try to login, you'll see "Cannot connect to the server" error
