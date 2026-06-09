using PRM.ConsoleClient.Infrastructure;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class ManageEmployeesScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("MANAGE EMPLOYEES");

            Console.WriteLine("1. Create Employee Profile");
            Console.WriteLine("2. View All Employees");
            Console.WriteLine("3. View Employee Details");
            Console.WriteLine("4. Update Employee Info");
            Console.WriteLine("5. Manage Employee Skills");
            Console.WriteLine("6. Assign Manager");
            Console.WriteLine("7. Back");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    await new CreateEmployeeScreen().ShowAsync();
                    break;
                case "2":
                    await new ViewAllEmployeesScreen().ShowAsync();
                    break;
                case "3":
                    await new ViewEmployeeDetailScreen().ShowAsync();
                    break;
                case "4":
                    await new UpdateEmployeeScreen().ShowAsync();
                    break;
                case "5":
                    await new ManageEmployeeSkillsScreen().ShowAsync();
                    break;
                case "6":
                    await new AssignManagerScreen().ShowAsync();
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
}
