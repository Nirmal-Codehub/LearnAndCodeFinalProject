# ============================================================
# PRM Tool - Environment Variable Setup Script
# Run this ONCE in PowerShell before starting the project
# ============================================================
#
# These are environment variables the app reads at startup.
# Setting them at the User level means they persist across reboots
# and you don't have to re-set them every session.
#
# HOW TO RUN:
#   Right-click this file -> "Run with PowerShell"
#   OR in PowerShell terminal:
#   .\setup-env.ps1
# ============================================================

Write-Host "Setting up PRM Tool environment variables..." -ForegroundColor Cyan

# -------------------------------------------------------
# JWT Secret Key
# This is used to sign and verify JWT tokens.
# Must be at least 32 characters long.
# Change this to your own random string before using.
# -------------------------------------------------------
$jwtSecret = "PRM_Tool_Secret_Key_2026_Change_This_To_Something_Random"

[System.Environment]::SetEnvironmentVariable(
    "JwtSettings__SecretKey",
    $jwtSecret,
    [System.EnvironmentVariableTarget]::User
)
Write-Host "  [OK] JwtSettings__SecretKey set" -ForegroundColor Green

# -------------------------------------------------------
# Connection String (optional - only if you want to
# override what's in appsettings.json)
# Uncomment and update the line below if needed.
# -------------------------------------------------------
# [System.Environment]::SetEnvironmentVariable(
#     "ConnectionStrings__DefaultConnection",
#     "Server=.\SQLEXPRESS;Database=PRMToolDb;Trusted_Connection=True;MultipleActiveResultSets=true",
#     [System.EnvironmentVariableTarget]::User
# )
# Write-Host "  [OK] ConnectionStrings__DefaultConnection set" -ForegroundColor Green

Write-Host ""
Write-Host "Done! Restart VS Code / your terminal for the changes to take effect." -ForegroundColor Yellow
Write-Host ""
Write-Host "NOTE: The AI API key (Gemini or Groq) is stored in the database." -ForegroundColor Cyan
Write-Host "      You set it through the Admin console after logging in." -ForegroundColor Cyan
Write-Host "      Go to: Admin Menu -> System Configuration -> Set LLM API Key" -ForegroundColor Cyan
