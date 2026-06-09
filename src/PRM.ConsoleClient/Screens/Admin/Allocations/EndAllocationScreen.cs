using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Allocations;

public class EndAllocationScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("END ALLOCATION");

        // Show all active allocations
        var listResult = await ApiClient.GetAsync<List<AllocationModel>>("/api/allocations");

        if (!listResult.IsSuccess)
        {
            ConsoleHelper.WriteError(listResult.Error ?? "Failed to load allocations.");
            Wait();
            return;
        }

        var allocations = listResult.Data!;

        if (allocations.Count == 0)
        {
            ConsoleHelper.WriteWarning("No active allocations to end.");
            Wait();
            return;
        }

        Console.WriteLine($"  {"ID",-6} {"Employee",-22} {"Project",-22} {"Util%",-7} {"From",-12} {"To"}");
        ConsoleHelper.DrawDivider();

        foreach (var a in allocations)
        {
            Console.WriteLine($"  {a.AllocationId,-6} {Truncate(a.EmployeeName, 22),-22} " +
                              $"{Truncate(a.ProjectName, 22),-22} {a.Percent + "%",-7} " +
                              $"{FormatDate(a.FromDate),-12} {FormatDate(a.ToDate)}");
        }

        ConsoleHelper.DrawDivider();
        Console.WriteLine();
        Console.Write("Enter Allocation ID to end : ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var allocationId))
        {
            ConsoleHelper.WriteError("Invalid Allocation ID. Please enter a number.");
            Wait();
            return;
        }

        var allocation = allocations.FirstOrDefault(a => a.AllocationId == allocationId);
        if (allocation == null)
        {
            ConsoleHelper.WriteError($"Allocation ID {allocationId} not found.");
            Wait();
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"  End: {allocation.EmployeeName} → {allocation.ProjectName} ({allocation.Percent}%)");
        Console.Write("  Confirm? [ Y ] Yes    [ B ] Cancel     Choice: ");
        var confirm = Console.ReadLine()?.Trim().ToUpper();

        if (confirm != "Y")
        {
            ConsoleHelper.WriteWarning("Cancelled.");
            Wait();
            return;
        }

        var result = await ApiClient.PutAsync<object>($"/api/allocations/{allocationId}/end", new { });

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess("  Allocation ended. Employee status updated to Bench if no other allocations.");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to end allocation.");

        Wait();
    }

    private static string FormatDate(string isoDate) =>
        DateOnly.TryParse(isoDate, out var d) ? d.ToString("dd-MM-yyyy") : isoDate;

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..(max - 1)] + "…";
}
