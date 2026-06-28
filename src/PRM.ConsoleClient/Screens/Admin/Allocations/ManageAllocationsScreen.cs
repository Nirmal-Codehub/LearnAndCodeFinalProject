using PRM.ConsoleClient.Infrastructure;

namespace PRM.ConsoleClient.Screens.Admin.Allocations;

public class ManageAllocationsScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("MANAGE ALLOCATIONS");

            Console.WriteLine("1. View All Active Allocations");
            Console.WriteLine("2. Allocate Employee to Project");
            Console.WriteLine("3. End Allocation");
            Console.WriteLine("4. Back");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    await new ViewAllAllocationsScreen().ShowAsync();
                    break;
                case "2":
                    await new AllocateEmployeeScreen().ShowAsync();
                    break;
                case "3":
                    await new EndAllocationScreen().ShowAsync();
                    break;
                case "4":
                    return;
                default:
                    ConsoleHelper.WriteError("Invalid option.");
                    Wait();
                    break;
            }
        }
    }
}
