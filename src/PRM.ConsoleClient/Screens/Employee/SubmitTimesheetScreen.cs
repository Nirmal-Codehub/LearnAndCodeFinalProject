using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Employee;

public class SubmitTimesheetScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("SUBMIT TIMESHEET");

        var meResult = await ApiClient.GetAsync<EmployeeSummaryModel>("/api/employees/me");
        if (!meResult.IsSuccess)
        {
            ConsoleHelper.WriteError(meResult.Error ?? "Could not find your employee profile.");
            Wait();
            return;
        }
        var employee = meResult.Data!;

        var allocResult = await ApiClient.GetAsync<List<AllocationModel>>($"/api/allocations/employee/{employee.Id}");
        if (!allocResult.IsSuccess || allocResult.Data!.Count == 0)
        {
            ConsoleHelper.WriteWarning("You have no active project allocations. Cannot submit a timesheet.");
            Wait();
            return;
        }
        var allocations = allocResult.Data!;

        // Current week's Monday
        var today = DateOnly.FromDateTime(DateTime.Today);
        var daysToMonday = (int)today.DayOfWeek == 0 ? 6 : (int)today.DayOfWeek - 1;
        var weekStart = today.AddDays(-daysToMonday);
        var weekEnd = weekStart.AddDays(6);

        Console.WriteLine($"  Employee : {employee.FullName}");
        Console.WriteLine($"  Week     : {weekStart:dd-MM-yyyy} to {weekEnd:dd-MM-yyyy}");
        Console.WriteLine();
        Console.WriteLine("  Enter hours for each project (0 or Enter to skip):");
        Console.WriteLine();

        var entries = new List<(int ProjectId, string ProjectName, decimal Hours, string[] Tags)>();

        foreach (var alloc in allocations)
        {
            Console.Write($"  {alloc.ProjectName} (ID:{alloc.ProjectId}, {alloc.Percent}%) — hours: ");
            var hoursInput = Console.ReadLine()?.Trim() ?? "0";

            if (!decimal.TryParse(hoursInput, out var hours) || hours <= 0)
                continue;

            Console.Write($"  Tags (comma-separated, Enter to skip)  : ");
            var tagsInput = Console.ReadLine()?.Trim() ?? string.Empty;
            var tags = string.IsNullOrWhiteSpace(tagsInput)
                ? Array.Empty<string>()
                : tagsInput.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            entries.Add((alloc.ProjectId, alloc.ProjectName, hours, tags));
        }

        if (entries.Count == 0)
        {
            ConsoleHelper.WriteWarning("No hours entered. Timesheet not submitted.");
            Wait();
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"  Summary:");
        foreach (var e in entries)
            Console.WriteLine($"    {e.ProjectName} : {e.Hours}h — [{string.Join(", ", e.Tags)}]");
        Console.WriteLine($"  Total: {entries.Sum(e => e.Hours)}h");
        Console.WriteLine();
        Console.Write("[ S ] Submit    [ B ] Back     Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpper();

        if (choice != "S")
        {
            ConsoleHelper.WriteWarning("Cancelled.");
            Wait();
            return;
        }

        var body = new
        {
            weekStartDate = weekStart,
            entries = entries.Select(e => new
            {
                projectId = e.ProjectId,
                hoursWorked = e.Hours,
                activityTags = e.Tags
            }).ToList()
        };

        var result = await ApiClient.PostAsync<object>("/api/timesheets", body);

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess($"  Timesheet submitted! {entries.Sum(e => e.Hours)}h for week of {weekStart:dd-MM-yyyy}.");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to submit timesheet.");

        Wait();
    }
}
