using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Screens.Employee;

namespace PRM.ConsoleClient.Screens.Menus;

public class EmployeeMenuScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader(
                $"Welcome, {SessionManager.FullName}!",
                $"{DateTime.Now:dd-MM-yyyy}");

            Console.WriteLine("  1. Submit Timesheet");
            Console.WriteLine("  2. View My Timesheets");
            Console.WriteLine("  3. View My Allocations");
            Console.WriteLine("  4. Logout");
            Console.WriteLine();
            Console.Write("  Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    await new SubmitTimesheetScreen().ShowAsync();
                    break;
                case "2":
                    await new ViewMyTimesheetsScreen().ShowAsync();
                    break;
                case "3":
                    await new ViewMyAllocationsScreen().ShowAsync();
                    break;
                case "4":
                    ApiClient.ClearAuthToken();
                    SessionManager.Clear();
                    return;
                default:
                    ConsoleHelper.WriteError("Invalid option. Enter 1–4.");
                    Wait();
                    break;
            }
        }
    }
}
