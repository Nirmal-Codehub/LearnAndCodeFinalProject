using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class UpdateEmployeeScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("UPDATE EMPLOYEE INFO");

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

        var findResult = await ApiClient.GetAsync<EmployeeDetailModel>($"/api/employees/{employeeId}");

        if (!findResult.IsSuccess)
        {
            ConsoleHelper.WriteError(findResult.Error ?? "Employee not found.");
            Wait();
            return;
        }

        var emp = findResult.Data!;

        Console.WriteLine();
        Console.WriteLine($"  Current Full Name  : {emp.FullName}");
        Console.WriteLine($"  Current Department : {emp.Department}");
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
            fullName = string.IsNullOrWhiteSpace(newName) ? emp.FullName : newName,
            department = string.IsNullOrWhiteSpace(newDept) ? emp.Department : newDept
        };

        var result = await ApiClient.PutAsync<object>($"/api/employees/{employeeId}", body);

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Failed to update employee.");
            Wait();
            return;
        }

        Console.WriteLine();
        ConsoleHelper.WriteSuccess("  Employee information updated successfully.");
        Wait();
    }
}
