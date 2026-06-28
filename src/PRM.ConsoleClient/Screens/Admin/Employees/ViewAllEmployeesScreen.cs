using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class ViewAllEmployeesScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("ALL RESOURCES");

        Console.WriteLine("  Filter options — press Enter to skip.");
        Console.Write("  Status (Bench/Allocated): ");
        var statusFilter = Console.ReadLine()?.Trim();

        Console.Write("  Department              : ");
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
            ConsoleHelper.WriteError(result.Error ?? "Failed to load resources.");
            Wait();
            return;
        }

        var resources = result.Data!;

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("ALL RESOURCES");

        if (resources.Count == 0)
        {
            ConsoleHelper.WriteWarning("No resources found matching the filter.");
            Wait();
            return;
        }

        Console.WriteLine($"{"ID",-5} {"Full Name",-22} {"Role",-10} {"Status",-12} {"Reports To"}");
        ConsoleHelper.DrawDivider();

        foreach (var r in resources)
        {
            var reportsTo = r.ManagerName ?? (r.ManagerId.HasValue ? $"ID:{r.ManagerId}" : "—");
            Console.WriteLine($"{r.Id,-5} {r.FullName,-22} {r.Role,-10} {r.Status,-12} {reportsTo}");
        }

        ConsoleHelper.DrawDivider();
        Console.WriteLine($"Total: {resources.Count}");
        Console.WriteLine();

        Wait();
    }
}
