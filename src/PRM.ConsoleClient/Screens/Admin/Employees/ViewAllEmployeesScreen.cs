using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class ViewAllEmployeesScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("ALL EMPLOYEES");

        Console.WriteLine("  Filter options — press Enter to skip.");
        Console.Write("  Status (Bench/Allocated): ");
        var statusFilter = Console.ReadLine()?.Trim();

        Console.Write("  Department             : ");
        var deptFilter = Console.ReadLine()?.Trim();

        var url = "/api/employees";
        var queryParts = new List<string>();

        if (!string.IsNullOrWhiteSpace(statusFilter))
            queryParts.Add($"status={Uri.EscapeDataString(statusFilter)}");

        if (!string.IsNullOrWhiteSpace(deptFilter))
            queryParts.Add($"department={Uri.EscapeDataString(deptFilter)}");

        if (queryParts.Count > 0)
            url += "?" + string.Join("&", queryParts);

        var result = await ApiClient.GetAsync<List<EmployeeSummaryModel>>(url);

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Failed to load employees.");
            Wait();
            return;
        }

        var employees = result.Data!;

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("ALL EMPLOYEES");

        if (employees.Count == 0)
        {
            ConsoleHelper.WriteWarning("No employees found matching the filter.");
            Wait();
            return;
        }

        Console.WriteLine($"{"ID",-5} {"Full Name",-22} {"Department",-18} {"Status",-10} {"Manager"}");
        ConsoleHelper.DrawDivider();

        foreach (var emp in employees)
        {
            var managerDisplay = emp.ManagerName ?? (emp.ManagerId.HasValue ? $"ID:{emp.ManagerId}" : "—");
            Console.WriteLine($"{emp.Id,-5} {emp.FullName,-22} {emp.Department,-18} {emp.Status,-10} {managerDisplay}");
        }

        ConsoleHelper.DrawDivider();
        Console.WriteLine($"Total: {employees.Count}");
        Console.WriteLine();

        Wait();
    }
}
