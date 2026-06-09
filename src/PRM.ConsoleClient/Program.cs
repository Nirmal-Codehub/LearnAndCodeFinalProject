using System.Text;
using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Screens.Auth;
using PRM.ConsoleClient.Screens.Menus;

Console.OutputEncoding = Encoding.UTF8;
Console.Title = "PRM Tool";

while (true)
{
    var exitRequested = await new LoginScreen().ShowAsync();

    if (exitRequested)
    {
        ConsoleHelper.Clear();
        Console.WriteLine("Goodbye!");
        break;
    }

    // Force password change blocks access to everything until done
    if (SessionManager.ForcePasswordChange)
    {
        await new ChangePasswordScreen().ShowAsync();
    }

    // Route to the correct menu based on the logged-in user's role
    while (SessionManager.IsLoggedIn)
    {
        switch (SessionManager.Role)
        {
            case "Admin":
                await new AdminMenuScreen().ShowAsync();
                break;
            case "Manager":
                await new ManagerMenuScreen().ShowAsync();
                break;
            case "Employee":
                await new EmployeeMenuScreen().ShowAsync();
                break;
            default:
                // Unknown role - log out and go back to login
                SessionManager.Clear();
                break;
        }
    }
}
