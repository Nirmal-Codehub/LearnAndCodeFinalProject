using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class CreateEmployeeScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("CREATE EMPLOYEE PROFILE");

        Console.WriteLine("  Link an existing user account to an employee profile.");
        Console.WriteLine("  The user must already exist (created via Manage Users).");
        Console.WriteLine();

        Console.Write("User ID or Username  : ");
        var query = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(query))
        {
            ConsoleHelper.WriteError("Input cannot be empty.");
            Wait();
            return;
        }

        // Look up the user first to confirm they exist
        var userResult = await ApiClient.GetAsync<UserSummaryModel>($"/api/users/{query}");

        if (!userResult.IsSuccess)
        {
            ConsoleHelper.WriteError(userResult.Error ?? "User not found.");
            Wait();
            return;
        }

        var user = userResult.Data!;

        Console.WriteLine();
        Console.WriteLine($"  User found : {user.FullName} ({user.Role.ToUpper()})");
        Console.WriteLine();

        Console.Write("Department           : ");
        var department = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.WriteLine();
        Console.Write("[ S ] Save    [ B ] Back     Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpper();

        if (choice != "S")
        {
            ConsoleHelper.WriteWarning("Cancelled.");
            Wait();
            return;
        }

        if (string.IsNullOrWhiteSpace(department))
        {
            ConsoleHelper.WriteError("Department is required.");
            Wait();
            return;
        }

        var body = new { userId = user.Id, department };
        var result = await ApiClient.PostAsync<EmployeeSummaryModel>("/api/employees", body);

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Failed to create employee profile.");
            Wait();
            return;
        }

        Console.WriteLine();
        ConsoleHelper.WriteSuccess($"  Employee profile created for '{result.Data!.FullName}'.");
        ConsoleHelper.WriteInfo($"  Employee ID: {result.Data.Id}   Department: {result.Data.Department}");
        Wait();
    }
}
