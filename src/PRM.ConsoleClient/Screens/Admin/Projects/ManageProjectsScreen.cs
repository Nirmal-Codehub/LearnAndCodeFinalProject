using PRM.ConsoleClient.Infrastructure;

namespace PRM.ConsoleClient.Screens.Admin.Projects;

public class ManageProjectsScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("MANAGE PROJECTS");

            Console.WriteLine("1. Create Project");
            Console.WriteLine("2. View All Projects");
            Console.WriteLine("3. View Project Details");
            Console.WriteLine("4. Update Project Info");
            Console.WriteLine("5. Manage Milestones");
            Console.WriteLine("6. Recalculate Project Health");
            Console.WriteLine("7. Back");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    await new CreateProjectScreen().ShowAsync();
                    break;
                case "2":
                    await new ViewAllProjectsScreen().ShowAsync();
                    break;
                case "3":
                    await new ViewProjectDetailScreen().ShowAsync();
                    break;
                case "4":
                    await new UpdateProjectScreen().ShowAsync();
                    break;
                case "5":
                    await new ManageMilestonesScreen().ShowAsync();
                    break;
                case "6":
                    await RecalculateHealthAsync();
                    break;
                case "7":
                    return;
                default:
                    ConsoleHelper.WriteError("Invalid option.");
                    Wait();
                    break;
            }
        }
    }

    private async Task RecalculateHealthAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("RECALCULATE PROJECT HEALTH");

        Console.WriteLine("  This will auto-evaluate and update the health status");
        Console.WriteLine("  of all active and planned projects based on:");
        Console.WriteLine("  - Overdue milestones");
        Console.WriteLine("  - Days remaining until project deadline");
        Console.WriteLine();
        Console.Write("  Confirm? (Y/N): ");

        var confirm = Console.ReadLine()?.Trim().ToUpper();
        if (confirm != "Y")
        {
            ConsoleHelper.WriteWarning("Cancelled.");
            Wait();
            return;
        }

        var result = await ApiClient.PostAsync<object>("/api/projects/health/recalculate", new { });

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Health recalculation failed.");
        }
        else
        {
            ConsoleHelper.WriteSuccess("Project health recalculated successfully.");
            Console.WriteLine("  View All Projects to see updated health status.");
        }

        Wait();
    }
}
