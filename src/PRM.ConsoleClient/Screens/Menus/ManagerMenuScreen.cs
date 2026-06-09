using PRM.ConsoleClient.Infrastructure;

namespace PRM.ConsoleClient.Screens.Menus;

public class ManagerMenuScreen : BaseScreen
{
    public Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader(
                $"Welcome, {SessionManager.FullName}!",
                $"{DateTime.Now:dd-MM-yyyy  HH:mm}");

            Console.WriteLine("1. Resource Dashboard   (coming in Phase 5)");
            Console.WriteLine("2. Allocate Resource    (coming in Phase 5)");
            Console.WriteLine("3. My Projects          (coming in Phase 7)");
            Console.WriteLine("4. Timesheets           (coming in Phase 6)");
            Console.WriteLine("5. AI Assistant         (coming in Phase 8)");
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
