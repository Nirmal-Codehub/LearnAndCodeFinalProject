using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;
using PRM.ConsoleClient.Screens.Admin.Allocations;
using PRM.ConsoleClient.Screens.Manager;

namespace PRM.ConsoleClient.Screens.Menus;

public class ManagerMenuScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader(
                $"Welcome, {SessionManager.FullName}!",
                $"{DateTime.Now:dd-MM-yyyy  HH:mm}");

            Console.WriteLine("1. View My Team");
            Console.WriteLine("2. Resource Dashboard");
            Console.WriteLine("3. Allocate Resource");
            Console.WriteLine("4. My Projects");
            Console.WriteLine("5. Team Timesheets");
            Console.WriteLine("6. AI Assistant         (coming in Phase 8)");
            Console.WriteLine("7. Logout");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    await ShowMyTeamAsync();
                    break;
                case "2":
                    await new ResourceDashboardScreen().ShowAsync();
                    break;
                case "3":
                    await new AllocateEmployeeScreen().ShowAsync();
                    break;
                case "4":
                    await new MyProjectsScreen().ShowAsync();
                    break;
                case "7":
                    ApiClient.ClearAuthToken();
                    SessionManager.Clear();
                    return;
                case "5":
                    await new TeamTimesheetsScreen().ShowAsync();
                    break;
                case "6":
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

    private async Task ShowMyTeamAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("MY TEAM");

        var result = await ApiClient.GetAsync<List<EmployeeSummaryModel>>("/api/employees");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Failed to load team.");
            Wait();
            return;
        }

        var team = result.Data!;

        if (team.Count == 0)
        {
            ConsoleHelper.WriteWarning("You have no team members assigned yet.");
            Wait();
            return;
        }

        Console.WriteLine($"{"ID",-5} {"Full Name",-22} {"Department",-18} {"Status"}");
        ConsoleHelper.DrawDivider();

        foreach (var emp in team)
            Console.WriteLine($"{emp.Id,-5} {emp.FullName,-22} {emp.Department,-18} {emp.Status}");

        ConsoleHelper.DrawDivider();
        Console.WriteLine($"Total: {team.Count}");
        Console.WriteLine();

        Wait();
    }
}
