using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;
using PRM.ConsoleClient.Screens.Admin.Allocations;

namespace PRM.ConsoleClient.Screens.Manager;

public class ResourceDashboardScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("RESOURCE DASHBOARD");

        var teamResult = await ApiClient.GetAsync<List<EmployeeSummaryModel>>("/api/employees");

        if (!teamResult.IsSuccess)
        {
            ConsoleHelper.WriteError(teamResult.Error ?? "Failed to load team.");
            Wait();
            return;
        }

        var team = teamResult.Data!;

        if (team.Count == 0)
        {
            ConsoleHelper.WriteWarning("You have no team members assigned yet.");
            Wait();
            return;
        }

        Console.WriteLine($"  {"ID",-5} {"Name",-22} {"Department",-18} {"Status",-10} {"Util%"}");
        ConsoleHelper.DrawDivider();

        foreach (var emp in team)
        {
            Console.ForegroundColor = emp.UtilisationPercent >= 100 ? ConsoleColor.Red
                : emp.UtilisationPercent >= 80 ? ConsoleColor.Yellow
                : ConsoleColor.Gray;

            Console.WriteLine($"  {emp.Id,-5} {emp.FullName,-22} {emp.Department,-18} {emp.Status,-10} {emp.UtilisationPercent}%");
            Console.ResetColor();
        }

        ConsoleHelper.DrawDivider();
        Console.WriteLine($"  Total team members: {team.Count}");
        Console.WriteLine();
        Console.WriteLine("[ A ] Allocate Employee    [ B ] Back");
        Console.Write("Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpper();

        if (choice == "A")
            await new AllocateEmployeeScreen().ShowAsync();
    }
}
