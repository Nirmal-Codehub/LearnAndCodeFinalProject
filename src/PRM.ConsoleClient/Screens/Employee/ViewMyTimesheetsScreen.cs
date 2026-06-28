using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Employee;

public class ViewMyTimesheetsScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("MY TIMESHEETS");

            var result = await ApiClient.GetAsync<List<TimesheetSummaryModel>>("/api/timesheets");

            if (!result.IsSuccess)
            {
                ConsoleHelper.WriteError(result.Error ?? "Failed to load timesheets.");
                Wait();
                return;
            }

            var timesheets = result.Data!;

            if (timesheets.Count == 0)
            {
                ConsoleHelper.WriteWarning("No timesheets submitted yet.");
                Wait();
                return;
            }

            Console.WriteLine($"  {"ID",-6} {"Week Starting",-14} {"Total Hours",-13} {"Status"}");
            ConsoleHelper.DrawDivider();

            foreach (var t in timesheets)
            {
                Console.ForegroundColor = t.Status == "Missed" ? ConsoleColor.Red : ConsoleColor.Gray;
                Console.WriteLine($"  {t.Id,-6} {FormatDate(t.WeekStartDate),-14} {t.TotalHours,-13} {t.Status}");
                Console.ResetColor();
            }

            ConsoleHelper.DrawDivider();
            Console.WriteLine($"  Total: {timesheets.Count}");
            Console.WriteLine();
            Console.WriteLine("[ V ] View Detail    [ B ] Back");
            Console.Write("Choice: ");
            var choice = Console.ReadLine()?.Trim().ToUpper();

            if (choice == "V")
            {
                Console.Write("Enter Timesheet ID : ");
                var idInput = Console.ReadLine()?.Trim();
                if (int.TryParse(idInput, out var tsId))
                    await ShowDetailAsync(tsId);
                else
                    ConsoleHelper.WriteError("Invalid ID.");
            }
            else if (choice == "B")
            {
                return;
            }
        }
    }

    private async Task ShowDetailAsync(int timesheetId)
    {
        var result = await ApiClient.GetAsync<TimesheetDetailModel>($"/api/timesheets/{timesheetId}");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Timesheet not found.");
            Wait();
            return;
        }

        var ts = result.Data!;

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("TIMESHEET DETAIL");

        Console.WriteLine($"  ID     : {ts.Id}");
        Console.WriteLine($"  Week   : {FormatDate(ts.WeekStartDate)}");
        Console.WriteLine($"  Status : {ts.Status}");
        Console.WriteLine();
        Console.WriteLine($"  {"Project",-26} {"Hours",-8} {"Tags"}");
        ConsoleHelper.DrawDivider();

        foreach (var e in ts.Entries)
        {
            var tags = e.ActivityTags.Count > 0 ? string.Join(", ", e.ActivityTags) : "—";
            Console.WriteLine($"  {e.ProjectName,-26} {e.HoursWorked,-8} {tags}");
        }

        Console.WriteLine();
        Wait();
    }

    private static string FormatDate(string isoDate) =>
        DateOnly.TryParse(isoDate, out var d) ? d.ToString("dd-MM-yyyy") : isoDate;
}
