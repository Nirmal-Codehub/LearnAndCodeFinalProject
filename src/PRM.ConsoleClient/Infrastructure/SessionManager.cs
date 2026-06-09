namespace PRM.ConsoleClient.Infrastructure;

public static class SessionManager
{
    public static bool IsLoggedIn { get; private set; }
    public static string Token { get; private set; } = string.Empty;
    public static int UserId { get; private set; }
    public static string FullName { get; private set; } = string.Empty;
    public static string Role { get; private set; } = string.Empty;
    public static bool ForcePasswordChange { get; private set; }

    public static void SetSession(string token, int userId, string fullName, string role, bool forcePasswordChange)
    {
        Token = token;
        UserId = userId;
        FullName = fullName;
        Role = role;
        ForcePasswordChange = forcePasswordChange;
        IsLoggedIn = true;
    }

    public static void ClearForcePasswordChange()
    {
        ForcePasswordChange = false;
    }

    public static void Clear()
    {
        Token = string.Empty;
        UserId = 0;
        FullName = string.Empty;
        Role = string.Empty;
        ForcePasswordChange = false;
        IsLoggedIn = false;
    }
}
