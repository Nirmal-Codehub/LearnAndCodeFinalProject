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
            Console.WriteLine("6. Back");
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
                    return;
                default:
                    ConsoleHelper.WriteError("Invalid option.");
                    Wait();
                    break;
            }
        }
    }
}
