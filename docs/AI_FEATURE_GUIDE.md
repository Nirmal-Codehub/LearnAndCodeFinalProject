# PRM Tool — AI Features Guide

## About the Project

The **Project & Resource Management (PRM) Tool** is a .NET 10 console application that helps delivery managers and administrators manage people, projects, and allocations.

Key capabilities:
- **Resource management** — employee profiles, skills, and bench/allocated status
- **Project tracking** — projects, milestones, health indicators
- **Allocation management** — assign people to projects with utilisation %
- **Timesheet tracking** — weekly timesheets with activity tags
- **AI-powered assistance** — two AI features available to Managers

The system uses a **Clean Architecture** approach across 5 projects:
`Domain → Application → Infrastructure → API → ConsoleClient`

---

## How the AI Works

### Provider Architecture

```
ConsoleClient
     │  HTTP POST
     ▼
PRM.API  (AIAssistantController)
     │  calls
     ▼
AIAssistantService  (Application layer)
     │  builds CandidateContext list from DB
     ▼
AIServiceRouter  (Infrastructure layer)
     │  reads LLMProvider from SystemConfigurations table
     ▼
GemmaAIService  ◄── currently configured
     │  HTTP POST to http://164.52.211.238/api/generate
     ▼
Gemma 3 (12B) model
```

The **provider is runtime-configurable** — Admin can switch between Gemma, Gemini, and Groq from the System Configuration screen without restarting the app.

---

### What data is sent to the AI

Before calling the model, the service collects:

| Data | Source | Purpose |
|------|--------|---------|
| Employee name + ID | Employees table | Identify candidates |
| Skills + proficiency | EmployeeSkills + Skills | Match requirements |
| Free capacity % | 100 minus sum of active allocation % | Ensure availability |
| Free hours/week | Free% × MaxWeeklyHours (system config) | Suggest allocation |
| Recent activity tags | ActivityTags (last 28 days) | Supporting evidence |

All of this is serialised into a structured plain-English prompt. **No raw database data is exposed** — only the fields listed above.

---

## Feature 1: Find Best Resource

**Menu:** AI Assistant → 1. Find Best Resource for a Requirement

**How it works:**
1. Manager types a plain-English requirement (e.g. *"need a Python backend developer"*)
2. The system loads **all active employees org-wide** with available capacity
3. A structured prompt is sent to Gemma listing the requirement + all candidates
4. Gemma returns a ranked JSON array of up to 5 best matches
5. Results are displayed with name, suggested allocation %, and reason

**Example prompt fragment:**
```
Project Requirement: "need a Python backend developer"

Available Employees:
- EmployeeId: 5 | Name: Karan Sinha | Skills: Python (Advanced), Django (Advanced) |
  Free Capacity: 50% (20 hrs/week) | Recent Work: python-backend, api-development
```

**Example output:**
```
#    Name                   Sugg%   Reason
─────────────────────────────────────────────────────
1    Karan Sinha            50%     Advanced Python with recent backend and Django work.
```

---

## Feature 2: Staff a Team (Multi-Role Single Pass)

**Menu:** AI Assistant → 2. Staff a Team (Multi-Role Single Pass)

**How it works:**
1. Manager defines multiple roles, each with required skills and minimum proficiency
2. All roles are sent to Gemma in **one single request**
3. Gemma fills every role, ensuring **no person is assigned twice**
4. Roles that cannot be filled are returned as **gaps** with a reason

**Gap types:**
| Type | Meaning | Action for manager |
|------|---------|-------------------|
| `NoSkill` | No employee in the org has this skill at the required level | Hire externally or train existing staff |
| `Allocated` | Someone has the skill but is currently fully occupied | Plan around their allocation end date |

**Example — staffing a banking portal:**
```
Roles to fill:
  1. Senior Java Developer   → Java (Advanced)
  2. DevOps Engineer         → Docker (Intermediate), Kubernetes (Intermediate)
  3. QA Tester               → Selenium (Intermediate)
```

**Example output:**
```
FILLED ROLES:
Role                         Assigned To            Alloc%   Reason
─────────────────────────────────────────────────────────────────────
Senior Java Developer        Karan Sinha            50%      Advanced Java...
QA Tester                    Meera Varma            30%      Advanced Selenium...

UNFILLED ROLES (GAPS):
DevOps Engineer  [SKILL NOT FOUND]
  Why: No employee has Docker at Intermediate level or above.

Filled: 2  |  Gaps: 1
```

---

## Feature 3: Project Risk Summary

**Menu:** AI Assistant → 3. Generate Project Risk Summary

**How it works:**
1. Manager selects a project
2. The system loads milestones (with overdue flags) and resource effort data (expected vs logged hours)
3. Gemma produces a 3–4 sentence risk assessment covering: overall risk level, top risk factors, and recommendations

---

## Configuring the AI Provider

Go to: **Admin → System Configuration → 2. Change LLM Provider**

| Provider | Notes |
|----------|-------|
| Gemma | Internal server — fast, no cost. **Recommended.** |
| Gemini | Google API — requires valid API key |
| Groq | Groq cloud API — requires valid API key |

The API key is stored in the `SystemConfigurations` database table and is never written to disk or source code.
