using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class UpdateEmployeeScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("UPDATE RESOURCE INFO");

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

        var findResult = await ApiClient.GetAsync<EmployeeDetailModel>($"/api/employees/{resourceId}");

        if (!findResult.IsSuccess)
        {
            ConsoleHelper.WriteError(findResult.Error ?? "Resource not found.");
            Wait();
            return;
        }

        var res = findResult.Data!;

        Console.WriteLine();
        Console.WriteLine($"  Current Full Name  : {res.FullName}");
        Console.WriteLine($"  Current Department : {res.Department}");
        Console.WriteLine();
        Console.WriteLine("  Press Enter to keep current value.");
        Console.WriteLine();

        Console.Write("New Full Name      : ");
        var newName = Console.ReadLine()?.Trim();

        Console.Write("New Department     : ");
        var newDept = Console.ReadLine()?.Trim();

        Console.WriteLine();
        Console.Write("[ S ] Save    [ B ] Back     Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpper();

        if (choice != "S")
        {
            ConsoleHelper.WriteWarning("Cancelled. No changes were saved.");
            Wait();
            return;
        }

        var body = new
        {
            fullName   = string.IsNullOrWhiteSpace(newName) ? res.FullName : newName,
            department = string.IsNullOrWhiteSpace(newDept) ? res.Department : newDept
        };

        var result = await ApiClient.PutAsync<object>($"/api/employees/{resourceId}", body);

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess("  Resource information updated successfully.");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to update resource.");

        Wait();
    }
}
