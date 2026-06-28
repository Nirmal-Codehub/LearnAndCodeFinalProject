using PRM.ConsoleClient.Infrastructure;

namespace PRM.ConsoleClient.Screens.Menus;

public class EmployeeMenuScreen : BaseScreen
{
    public Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader(
                $"Welcome, {SessionManager.FullName}!",
                $"{DateTime.Now:dd-MM-yyyy}");

            Console.WriteLine("1. Submit Timesheet     (coming in Phase 6)");
            Console.WriteLine("2. View My Timesheets   (coming in Phase 6)");
            Console.WriteLine("3. View My Allocations  (coming in Phase 6)");
            Console.WriteLine("4. Logout");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            if (option == "4")
            {
                ApiClient.ClearAuthToken();
                SessionManager.Clear();
                return Task.CompletedTask;
            }

            if (option is "1" or "2" or "3")
            {
                ConsoleHelper.WriteWarning("This feature is not implemented yet. It will be added in an upcoming phase.");
                Wait();
            }
            else
            {
                ConsoleHelper.WriteError("Invalid option.");
                Wait();
            }
        }
    }
}
