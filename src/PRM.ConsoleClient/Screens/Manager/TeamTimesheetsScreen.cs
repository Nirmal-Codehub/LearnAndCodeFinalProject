
using System.Globalization;
using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Manager;

public class TeamTimesheetsScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("TEAM TIMESHEETS");

        // Default to last completed week (Monday)
        var today = DateOnly.FromDateTime(DateTime.Today);
        var daysToMonday = (int)today.DayOfWeek == 0 ? 6 : (int)today.DayOfWeek - 1;
        var defaultWeek = today.AddDays(-daysToMonday - 7); // Previous week

        Console.WriteLine($"  Default week: {defaultWeek:dd-MM-yyyy} (last week)");
        Console.Write($"  Week start (DD-MM-YYYY, Enter for default): ");
        var input = Console.ReadLine()?.Trim();

        DateOnly weekStart;
        if (string.IsNullOrWhiteSpace(input))
        {
            weekStart = defaultWeek;
        }
        else if (!DateOnly.TryParseExact(input, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out weekStart))
        {
            ConsoleHelper.WriteError("Invalid date. Use DD-MM-YYYY format.");
            Wait();
            return;
        }

        if (weekStart.DayOfWeek != DayOfWeek.Monday)
        {
            ConsoleHelper.WriteError("Date must be a Monday.");
            Wait();
            return;
        }

        var result = await ApiClient.GetAsync<List<TeamTimesheetEntryModel>>(
            $"/api/timesheets/team?weekStart={weekStart:yyyy-MM-dd}");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Failed to load team timesheets.");
            Wait();
            return;
        }

        var entries = result.Data!;

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("TEAM TIMESHEETS");
        Console.WriteLine($"  Week: {weekStart:dd-MM-yyyy} to {weekStart.AddDays(6):dd-MM-yyyy}");
        Console.WriteLine();

        if (entries.Count == 0)
        {
            ConsoleHelper.WriteWarning("No team members found or no data for this week.");
            Wait();
            return;
        }

        Console.WriteLine($"  {"Employee",-22} {"Project",-22} {"Hours",-8} {"Status"}");
        ConsoleHelper.DrawDivider();

        foreach (var entry in entries)
        {
            Console.ForegroundColor = entry.Status == "Not Submitted" ? ConsoleColor.Red
                : entry.Status == "Missed" ? ConsoleColor.DarkRed
                : ConsoleColor.Gray;
            Console.WriteLine($"  {entry.EmployeeName,-22} {entry.ProjectName,-22} {entry.Hours,-8} {entry.Status}");
            Console.ResetColor();
        }

        ConsoleHelper.DrawDivider();
        var submitted = entries.Where(e => e.Status == "Submitted").Select(e => e.EmployeeName).Distinct().Count();
        var notSubmitted = entries.Where(e => e.Status == "Not Submitted").Select(e => e.EmployeeName).Distinct().Count();
        Console.WriteLine($"  Submitted: {submitted}  |  Not Submitted: {notSubmitted}");
        Console.WriteLine();

        Wait();
    }
}
