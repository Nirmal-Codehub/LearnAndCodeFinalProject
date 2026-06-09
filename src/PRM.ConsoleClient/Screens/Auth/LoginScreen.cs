using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Auth;

public class LoginScreen : BaseScreen
{
    // Returns true if the user chose to Exit the application
    public async Task<bool> ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader(
                "PROJECT & RESOURCE MANAGEMENT TOOL",
                "Learn & Code - Final Project");

            Console.WriteLine("1. Login");
            Console.WriteLine("2. Exit");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    var loggedIn = await HandleLoginAsync();
                    if (loggedIn) return false;
                    break;
                case "2":
                    return true;
                default:
                    ConsoleHelper.WriteError("Invalid option. Please enter 1 or 2.");
                    Wait();
                    break;
            }
        }
    }

    private async Task<bool> HandleLoginAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("LOGIN");

        Console.Write("Username : ");
        var username = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Password : ");
        var password = ConsoleHelper.ReadPassword();

        Console.WriteLine();
        Console.Write("Logging in...");

        var response = await ApiClient.PostAsync<LoginResponseModel>(
            "api/auth/login",
            new { username, password });

        if (!response.IsSuccess)
        {
            Console.WriteLine();
            ConsoleHelper.WriteError(response.Error!);
            Wait();
            return false;
        }

        var data = response.Data!;
        SessionManager.SetSession(
            data.Token,
            data.UserId,
            data.FullName,
            data.Role,
            data.ForcePasswordChange);

        ApiClient.SetAuthToken(data.Token);
        return true;
    }
}
