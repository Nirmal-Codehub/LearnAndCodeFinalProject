using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Allocations;

public class ViewAllAllocationsScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("ALL ACTIVE ALLOCATIONS");

        var result = await ApiClient.GetAsync<List<AllocationModel>>("/api/allocations");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Failed to load allocations.");
            Wait();
            return;
        }

        var allocations = result.Data!;

        if (allocations.Count == 0)
        {
            ConsoleHelper.WriteWarning("No active allocations found.");
            Wait();
            return;
        }

        Console.WriteLine($"{"ID",-6} {"Employee",-22} {"Project",-22} {"Util%",-7} {"From",-12} {"To"}");
        ConsoleHelper.DrawDivider();

        foreach (var a in allocations)
        {
            Console.WriteLine($"{a.AllocationId,-6} {Truncate(a.EmployeeName, 22),-22} " +
                              $"{Truncate(a.ProjectName, 22),-22} {a.Percent + "%",-7} " +
                              $"{FormatDate(a.FromDate),-12} {FormatDate(a.ToDate)}");
        }

        ConsoleHelper.DrawDivider();
        Console.WriteLine($"Total: {allocations.Count}");
        Console.WriteLine();

        Wait();
    }

    private static string FormatDate(string isoDate) =>
        DateOnly.TryParse(isoDate, out var d) ? d.ToString("dd-MM-yyyy") : isoDate;

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..(max - 1)] + "…";
}
