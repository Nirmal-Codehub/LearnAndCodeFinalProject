using PRM.ConsoleClient.Infrastructure;

namespace PRM.ConsoleClient.Screens.Admin;

public class ManageUsersScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("MANAGE USERS");

            Console.WriteLine("1. Create User Account");
            Console.WriteLine("2. View All Users");
            Console.WriteLine("3. Reset User Password");
            Console.WriteLine("4. Deactivate User");
            Console.WriteLine("5. Back");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    await new CreateUserScreen().ShowAsync();
                    break;
                case "2":
                    await new ViewAllUsersScreen().ShowAsync();
                    break;
                case "3":
                    await new ResetPasswordScreen().ShowAsync();
                    break;
                case "4":
                    await new DeactivateUserScreen().ShowAsync();
                    break;
                case "5":
                    return;
                default:
                    ConsoleHelper.WriteError("Invalid option.");
                    Wait();
                    break;
            }
        }
    }
}
