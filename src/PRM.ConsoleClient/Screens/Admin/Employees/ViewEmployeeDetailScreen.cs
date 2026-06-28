using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class ViewEmployeeDetailScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("RESOURCE DETAILS");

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

        Console.Write("Enter Resource ID : ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var resourceId))
        {
            ConsoleHelper.WriteError("Invalid Resource ID. Please enter a number.");
            Wait();
            return;
        }

        var result = await ApiClient.GetAsync<EmployeeDetailModel>($"/api/employees/{resourceId}");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Resource not found.");
            Wait();
            return;
        }

        var res = result.Data!;

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("RESOURCE DETAILS");

        Console.WriteLine($"  ID         : {res.Id}");
        Console.WriteLine($"  Full Name  : {res.FullName}");
        Console.WriteLine($"  Role       : {res.Role}");
        Console.WriteLine($"  Department : {res.Department}");
        Console.WriteLine($"  Status     : {res.Status}");
        Console.WriteLine($"  Reports To : {res.ManagerName ?? (res.ManagerId.HasValue ? $"User ID {res.ManagerId}" : "—")}");
        Console.WriteLine();

        Console.WriteLine("  SKILLS:");
        ConsoleHelper.DrawDivider();

        if (res.Skills.Count == 0)
        {
            Console.WriteLine("  No skills on record.");
        }
        else
        {
            Console.WriteLine($"  {"Skill Name",-20} {"Category",-12} {"Proficiency"}");
            foreach (var skill in res.Skills)
                Console.WriteLine($"  {skill.Name,-20} {skill.Category,-12} {skill.Proficiency}");
        }

        Console.WriteLine();

        Console.WriteLine("  ACTIVE ALLOCATIONS:");
        ConsoleHelper.DrawDivider();

        if (res.ActiveAllocations.Count == 0)
        {
            Console.WriteLine("  No active project allocations.");
        }
        else
        {
            Console.WriteLine($"  {"Project",-20} {"Util%",-7} {"From",-12} {"To"}");
            foreach (var alloc in res.ActiveAllocations)
                Console.WriteLine($"  {alloc.ProjectName,-20} {alloc.Percent + "%",-7} {alloc.FromDate,-12} {alloc.ToDate}");
        }

        Console.WriteLine();
        Wait();
    }
}
