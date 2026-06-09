using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin;

public class DeactivateUserScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("DEACTIVATE USER");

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
        Console.WriteLine($"  User   : {user.FullName} ({user.Role.ToUpper()})");
        Console.WriteLine($"  Status : {(user.IsActive ? "Active" : "Inactive")}");
        Console.WriteLine();

        if (!user.IsActive)
        {
            ConsoleHelper.WriteWarning("This user is already deactivated.");
            Wait();
            return;
        }

        Console.Write("Deactivate this account?   [ Y ] Yes    [ B ] Back     Choice: ");
        var confirm = Console.ReadLine()?.Trim().ToUpper();

        if (confirm != "Y")
        {
            ConsoleHelper.WriteWarning("Cancelled. Account was not deactivated.");
            Wait();
            return;
        }

        var deactivateResult = await ApiClient.PutAsync<object>($"/api/users/{user.Id}/deactivate", new { });

        if (!deactivateResult.IsSuccess)
        {
            ConsoleHelper.WriteError(deactivateResult.Error ?? "Failed to deactivate user.");
            Wait();
            return;
        }

        Console.WriteLine();
        ConsoleHelper.WriteSuccess($"  '{user.FullName}' has been deactivated.");
        ConsoleHelper.WriteInfo("  Their data is preserved. You can reactivate them later from View All Users.");
        Wait();
    }
}
