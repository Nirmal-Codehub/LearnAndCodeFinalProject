using PRM.ConsoleClient.Infrastructure;

namespace PRM.ConsoleClient.Screens.Menus;

public class AdminMenuScreen : BaseScreen
{
    public Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader(
                "ADMIN PANEL",
                $"Welcome, {SessionManager.FullName}  |  {DateTime.Now:dd-MM-yyyy  HH:mm}");

            Console.WriteLine("1. Manage Employees        (coming in Phase 3)");
            Console.WriteLine("2. Manage Projects         (coming in Phase 4)");
            Console.WriteLine("3. View All Allocations    (coming in Phase 5)");
            Console.WriteLine("4. Manage Users            (coming in Phase 2)");
            Console.WriteLine("5. System Configuration    (coming in Phase 9)");
            Console.WriteLine("6. Logout");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            if (option == "6")
            {
                ApiClient.ClearAuthToken();
                SessionManager.Clear();
                return Task.CompletedTask;
            }

            if (option is "1" or "2" or "3" or "4" or "5")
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
