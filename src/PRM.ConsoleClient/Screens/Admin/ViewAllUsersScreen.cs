using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin;

public class ViewAllUsersScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("ALL USERS");

        var result = await ApiClient.GetAsync<List<UserSummaryModel>>("/api/users");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Failed to load users.");
            Wait();
            return;
        }

        var users = result.Data!;

        if (users.Count == 0)
        {
            ConsoleHelper.WriteWarning("No users found.");
            Wait();
            return;
        }

        Console.WriteLine($"{"ID",-5} {"Username",-20} {"Role",-10} {"Status"}");
        ConsoleHelper.DrawDivider();

        foreach (var user in users)
        {
            Console.Write($"{user.Id,-5} {user.Username,-20} {user.Role.ToUpper(),-10} ");
            Console.ForegroundColor = user.IsActive ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(user.IsActive ? "Active" : "Inactive");
            Console.ResetColor();
        }

        ConsoleHelper.DrawDivider();

        var active = users.Count(u => u.IsActive);
        Console.WriteLine($"Total: {users.Count}   Active: {active}   Inactive: {users.Count - active}");
        Console.WriteLine();
        Console.Write("[ R ] Reactivate a user    [ B ] Back     Choice: ");

        var choice = Console.ReadLine()?.Trim().ToUpper();

        if (choice != "R")
            return;

        await HandleReactivateAsync(users);
    }

    private async Task HandleReactivateAsync(List<UserSummaryModel> users)
    {
        Console.Write("\nEnter User ID to reactivate: ");
        var idInput = Console.ReadLine()?.Trim();

        if (!int.TryParse(idInput, out var userId))
        {
            ConsoleHelper.WriteError("Invalid User ID. Please enter a number.");
            Wait();
            return;
        }

        var findResult = await ApiClient.GetAsync<UserSummaryModel>($"/api/users/{userId}");

        if (!findResult.IsSuccess)
        {
            ConsoleHelper.WriteError(findResult.Error ?? "User not found.");
            Wait();
            return;
        }

        var user = findResult.Data!;

        Console.WriteLine();
        Console.WriteLine($"  User   : {user.FullName} ({user.Role.ToUpper()})");
        Console.WriteLine($"  Status : {(user.IsActive ? "Active" : "Inactive")}");
        Console.WriteLine();

        if (user.IsActive)
        {
            ConsoleHelper.WriteWarning("This user is already active. Nothing to reactivate.");
            Wait();
            return;
        }

        Console.Write("Reactivate this account?   [ Y ] Yes    [ B ] Cancel     Choice: ");
        var confirm = Console.ReadLine()?.Trim().ToUpper();

        if (confirm != "Y")
        {
            ConsoleHelper.WriteWarning("Cancelled.");
            Wait();
            return;
        }

        var reactivateResult = await ApiClient.PutAsync<object>($"/api/users/{userId}/reactivate", new { });

        if (!reactivateResult.IsSuccess)
        {
            ConsoleHelper.WriteError(reactivateResult.Error ?? "Failed to reactivate user.");
            Wait();
            return;
        }

        Console.WriteLine();
        ConsoleHelper.WriteSuccess($"  '{user.FullName}' has been reactivated successfully.");
        Wait();
    }
}
