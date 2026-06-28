using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin;

public class ResetPasswordScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("RESET USER PASSWORD");

        Console.Write("Enter Username or User ID  : ");
        var query = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(query))
        {
            ConsoleHelper.WriteError("Input cannot be empty.");
            Wait();
            return;
        }

        var findResult = await ApiClient.GetAsync<UserSummaryModel>($"/api/users/{query}");

        if (!findResult.IsSuccess)
        {
            ConsoleHelper.WriteError(findResult.Error ?? "User not found.");
            Wait();
            return;
        }

        var user = findResult.Data!;

        Console.WriteLine();
        Console.WriteLine($"  User found : {user.FullName} ({user.Role.ToUpper()})");
        Console.WriteLine($"  Status     : {(user.IsActive ? "Active" : "Inactive")}");
        Console.WriteLine();

        Console.Write("New Temporary Password     : ");
        var newPassword = ConsoleHelper.ReadPassword();

        Console.WriteLine();
        Console.Write("[ S ] Save    [ B ] Back     Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpper();

        if (choice != "S")
        {
            ConsoleHelper.WriteWarning("Cancelled. Password was not changed.");
            Wait();
            return;
        }

        if (string.IsNullOrWhiteSpace(newPassword))
        {
            ConsoleHelper.WriteError("Password cannot be empty.");
            Wait();
            return;
        }

        var body = new { newTemporaryPassword = newPassword };
        var resetResult = await ApiClient.PutAsync<object>($"/api/users/{user.Id}/reset-password", body);

        if (!resetResult.IsSuccess)
        {
            ConsoleHelper.WriteError(resetResult.Error ?? "Failed to reset password.");
            Wait();
            return;
        }

        Console.WriteLine();
        ConsoleHelper.WriteSuccess("  Password reset successfully.");
        ConsoleHelper.WriteInfo($"  '{user.FullName}' will be prompted to change it on next login.");
        Wait();
    }
}
