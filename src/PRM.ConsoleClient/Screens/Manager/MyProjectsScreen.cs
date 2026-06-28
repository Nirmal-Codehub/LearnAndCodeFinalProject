using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;
using PRM.ConsoleClient.Screens.Admin.Projects;

namespace PRM.ConsoleClient.Screens.Manager;

public class MyProjectsScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("MY PROJECTS");

            var result = await ApiClient.GetAsync<List<ProjectSummaryModel>>("/api/projects");

            if (!result.IsSuccess)
            {
                ConsoleHelper.WriteError(result.Error ?? "Failed to load projects.");
                Wait();
                return;
            }

            var projects = result.Data!;

            if (projects.Count == 0)
            {
                ConsoleHelper.WriteWarning("You have no projects assigned.");
                Wait();
                return;
            }

            Console.WriteLine($"{"ID",-5} {"Name",-22} {"End Date",-12} {"Status",-11} {"Health",-10} {"SP"}");
            ConsoleHelper.DrawDivider();

            foreach (var p in projects)
            {
                var endDisplay = FormatDate(p.EndDate);
                var spDisplay = $"{p.CompletedStoryPoints}/{p.TotalStoryPoints}";

                Console.Write($"{p.Id,-5} {Truncate(p.Name, 22),-22} {endDisplay,-12} {p.Status,-11} ");

                Console.ForegroundColor = p.Health switch
                {
                    "OnTrack"   => ConsoleColor.Green,
                    "Attention" => ConsoleColor.Yellow,
                    "AtRisk"    => ConsoleColor.Red,
                    _           => ConsoleColor.Gray
                };
                Console.Write($"{p.Health,-10}");
                Console.ResetColor();

                Console.WriteLine($"   {spDisplay}");
            }

            ConsoleHelper.DrawDivider();
            Console.WriteLine($"Total: {projects.Count}");
            Console.WriteLine();
            Console.WriteLine("[ V ] View Detail    [ M ] Manage Milestones    [ B ] Back");
            Console.Write("Choice: ");
            var choice = Console.ReadLine()?.Trim().ToUpper();

            switch (choice)
            {
                case "V":
                    await new ViewProjectDetailScreen().ShowAsync();
                    break;
                case "M":
                    await new ManageMilestonesScreen().ShowAsync();
                    break;
                case "B":
                    return;
                default:
                    ConsoleHelper.WriteError("Invalid option.");
                    Wait();
                    break;
            }
        }
    }

    private static string FormatDate(string isoDate)
    {
        if (DateOnly.TryParse(isoDate, out var d))
            return d.ToString("dd-MM-yyyy");
        return isoDate;
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..(maxLength - 1)] + "…";
}
