using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Employee;

public class ViewMyAllocationsScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("MY ALLOCATIONS");

        var meResult = await ApiClient.GetAsync<EmployeeSummaryModel>("/api/employees/me");
        if (!meResult.IsSuccess)
        {
            ConsoleHelper.WriteError(meResult.Error ?? "Could not find your employee profile.");
            Wait();
            return;
        }
        var employee = meResult.Data!;

        var result = await ApiClient.GetAsync<List<AllocationModel>>($"/api/allocations/employee/{employee.Id}");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Failed to load allocations.");
            Wait();
            return;
        }

        var allocations = result.Data!;

        Console.WriteLine($"  Employee : {employee.FullName}");
        Console.WriteLine($"  Status   : {employee.Status}  |  Utilisation: {employee.UtilisationPercent}%");
        Console.WriteLine();

        if (allocations.Count == 0)
        {
            ConsoleHelper.WriteWarning("No active allocations. You are on the bench.");
        }
        else
        {
            Console.WriteLine($"  {"Project",-26} {"Util%",-7} {"From",-12} {"To"}");
            ConsoleHelper.DrawDivider();

            foreach (var a in allocations)
                Console.WriteLine($"  {a.ProjectName,-26} {a.Percent + "%",-7} {FormatDate(a.FromDate),-12} {FormatDate(a.ToDate)}");

            ConsoleHelper.DrawDivider();
            Console.WriteLine($"  Total utilisation: {allocations.Sum(a => a.Percent)}%");
        }

        Console.WriteLine();
        Wait();
    }

    private static string FormatDate(string isoDate) =>
        DateOnly.TryParse(isoDate, out var d) ? d.ToString("dd-MM-yyyy") : isoDate;
}
