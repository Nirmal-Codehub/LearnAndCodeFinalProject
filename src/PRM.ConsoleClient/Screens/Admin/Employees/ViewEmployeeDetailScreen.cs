using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class ViewEmployeeDetailScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("EMPLOYEE DETAILS");

        var listResult = await ApiClient.GetAsync<List<EmployeeSummaryModel>>("/api/employees");
        if (listResult.IsSuccess && listResult.Data!.Count > 0)
        {
            Console.WriteLine($"  {"ID",-6} {"Name",-24} {"Department",-16} {"Status"}");
            ConsoleHelper.DrawDivider();
            foreach (var e in listResult.Data!)
                Console.WriteLine($"  {e.Id,-6} {e.FullName,-24} {e.Department,-16} {e.Status}");
            ConsoleHelper.DrawDivider();
            Console.WriteLine();
        }

        Console.Write("Enter Employee ID : ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var employeeId))
        {
            ConsoleHelper.WriteError("Invalid Employee ID. Please enter a number.");
            Wait();
            return;
        }

        var result = await ApiClient.GetAsync<EmployeeDetailModel>($"/api/employees/{employeeId}");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Employee not found.");
            Wait();
            return;
        }

        var emp = result.Data!;

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("EMPLOYEE DETAILS");

        Console.WriteLine($"  ID         : {emp.Id}");
        Console.WriteLine($"  Full Name  : {emp.FullName}");
        Console.WriteLine($"  Department : {emp.Department}");
        Console.WriteLine($"  Status     : {emp.Status}");
        Console.WriteLine($"  Manager    : {emp.ManagerName ?? (emp.ManagerId.HasValue ? $"User ID {emp.ManagerId}" : "Not assigned")}");
        Console.WriteLine();

        // Skills
        Console.WriteLine("  SKILLS:");
        ConsoleHelper.DrawDivider();

        if (emp.Skills.Count == 0)
        {
            Console.WriteLine("  No skills on record.");
        }
        else
        {
            Console.WriteLine($"  {"Skill Name",-20} {"Category",-12} {"Proficiency"}");
            foreach (var skill in emp.Skills)
                Console.WriteLine($"  {skill.Name,-20} {skill.Category,-12} {skill.Proficiency}");
        }

        Console.WriteLine();

        // Active allocations
        Console.WriteLine("  ACTIVE ALLOCATIONS:");
        ConsoleHelper.DrawDivider();

        if (emp.ActiveAllocations.Count == 0)
        {
            Console.WriteLine("  No active project allocations.");
        }
        else
        {
            Console.WriteLine($"  {"Project",-20} {"Util%",-7} {"From",-12} {"To"}");
            foreach (var alloc in emp.ActiveAllocations)
                Console.WriteLine($"  {alloc.ProjectName,-20} {alloc.Percent + "%",-7} {alloc.FromDate,-12} {alloc.ToDate}");
        }

        Console.WriteLine();
        Wait();
    }
}
