using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Screens.Admin;
using PRM.ConsoleClient.Screens.Admin.Employees;

namespace PRM.ConsoleClient.Screens.Menus;

public class AdminMenuScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader(
                "ADMIN PANEL",
                $"Welcome, {SessionManager.FullName}  |  {DateTime.Now:dd-MM-yyyy  HH:mm}");

            Console.WriteLine("1. Manage Employees");
            Console.WriteLine("2. Manage Projects         (coming in Phase 4)");
            Console.WriteLine("3. View All Allocations    (coming in Phase 5)");
            Console.WriteLine("4. Manage Users");
            Console.WriteLine("5. System Configuration    (coming in Phase 9)");
            Console.WriteLine("6. Logout");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    await new ManageEmployeesScreen().ShowAsync();
                    break;
                case "4":
                    await new ManageUsersScreen().ShowAsync();
                    break;
                case "6":
                    ApiClient.ClearAuthToken();
                    SessionManager.Clear();
                    return;
                case "2" or "3" or "5":
                    ConsoleHelper.WriteWarning("This feature is not implemented yet. It will be added in an upcoming phase.");
                    Wait();
                    break;
                default:
                    ConsoleHelper.WriteError("Invalid option.");
                    Wait();
                    break;
            }
        }
    }
}
