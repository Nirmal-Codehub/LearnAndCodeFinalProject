using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class AssignManagerScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("ASSIGN MANAGER TO RESOURCE");

        var listResult = await ApiClient.GetAsync<List<EmployeeSummaryModel>>("/api/employees");
        if (listResult.IsSuccess && listResult.Data!.Count > 0)
        {
            Console.WriteLine($"  {"ID",-6} {"Name",-24} {"Department",-16} {"Status"}");
            ConsoleHelper.DrawDivider();
            foreach (var r in listResult.Data!)
                Console.WriteLine($"  {r.Id,-6} {r.FullName,-24} {r.Department,-16} {r.Status}");
            ConsoleHelper.DrawDivider();
            Console.WriteLine();
        }

        Console.Write("Enter Resource ID :");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var employeeId))
        {
            ConsoleHelper.WriteError("Invalid Resource ID. Please enter a number.");
            Wait();
            return;
        }

        var empResult = await ApiClient.GetAsync<EmployeeDetailModel>($"/api/employees/{employeeId}");

        if (!empResult.IsSuccess)
        {
            ConsoleHelper.WriteError(empResult.Error ?? "Employee not found.");
            Wait();
            return;
        }

        var emp = empResult.Data!;

        Console.WriteLine();
        Console.WriteLine($"  Resource        :{emp.FullName}");
        Console.WriteLine($"  Current Manager : {emp.ManagerName ?? "Not assigned"}");
        Console.WriteLine();

        // Show list of available managers
        var usersResult = await ApiClient.GetAsync<List<UserSummaryModel>>("/api/users");

        if (usersResult.IsSuccess)
        {
            var managers = usersResult.Data!
                .Where(u => u.Role.Equals("Manager", StringComparison.OrdinalIgnoreCase) && u.IsActive)
                .ToList();

            if (managers.Count > 0)
            {
                Console.WriteLine("  Available Managers:");
                Console.WriteLine($"  {"User ID",-10} {"Username",-20} {"Full Name"}");
                ConsoleHelper.DrawDivider();
                foreach (var m in managers)
                    Console.WriteLine($"  {m.Id,-10} {m.Username,-20} {m.FullName}");
                Console.WriteLine();
            }
        }

        Console.Write("Enter Manager User ID or Username : ");
        var managerQuery = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(managerQuery))
        {
            ConsoleHelper.WriteError("Input cannot be empty.");
            Wait();
            return;
        }

        // Look up the manager user
        var managerResult = await ApiClient.GetAsync<UserSummaryModel>($"/api/users/{managerQuery}");

        if (!managerResult.IsSuccess)
        {
            ConsoleHelper.WriteError(managerResult.Error ?? "Manager user not found.");
            Wait();
            return;
        }

        var manager = managerResult.Data!;

        Console.WriteLine();
        Console.WriteLine($"  Assign  : {manager.FullName} ({manager.Role.ToUpper()})");
        Console.Write($"  as manager to '{emp.FullName}'?   [ Y ] Yes    [ B ] Cancel     Choice: ");

        var confirm = Console.ReadLine()?.Trim().ToUpper();

        if (confirm != "Y")
        {
            ConsoleHelper.WriteWarning("Cancelled.");
            Wait();
            return;
        }

        var body = new { managerUserId = manager.Id };
        var result = await ApiClient.PutAsync<object>($"/api/employees/{employeeId}/assign-manager", body);

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess($"  '{manager.FullName}' has been assigned as manager to '{emp.FullName}'.");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to assign manager.");

        Wait();
    }
}
