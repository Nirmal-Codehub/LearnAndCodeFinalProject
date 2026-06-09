using System.Globalization;
using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Allocations;

public class AllocateEmployeeScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("ALLOCATE EMPLOYEE TO PROJECT");

            // Show available employees
            var empResult = await ApiClient.GetAsync<List<EmployeeSummaryModel>>("/api/employees");
            if (empResult.IsSuccess && empResult.Data!.Count > 0)
            {
                Console.WriteLine($"  {"ID",-5} {"Name",-22} {"Department",-18} {"Status",-10} {"Util%"}");
                ConsoleHelper.DrawDivider();
                foreach (var e in empResult.Data)
                    Console.WriteLine($"  {e.Id,-5} {Truncate(e.FullName, 22),-22} {Truncate(e.Department, 18),-18} {e.Status,-10} {e.UtilisationPercent}%");
                ConsoleHelper.DrawDivider();
                Console.WriteLine();
            }

            Console.Write("Employee ID          : ");
            var empInput = Console.ReadLine()?.Trim() ?? string.Empty;

            // Show available projects
            var projResult = await ApiClient.GetAsync<List<ProjectSummaryModel>>("/api/projects");
            if (projResult.IsSuccess && projResult.Data!.Count > 0)
            {
                Console.WriteLine();
                Console.WriteLine($"  {"ID",-5} {"Name",-28} {"Status"}");
                ConsoleHelper.DrawDivider();
                foreach (var p in projResult.Data.Where(p => p.Status != "Completed"))
                    Console.WriteLine($"  {p.Id,-5} {Truncate(p.Name, 28),-28} {p.Status}");
                ConsoleHelper.DrawDivider();
                Console.WriteLine();
            }

            Console.Write("Project ID           : ");
            var projInput = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Utilisation % (1-100): ");
            var utilInput = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("From Date (DD-MM-YYYY): ");
            var fromInput = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("To Date   (DD-MM-YYYY): ");
            var toInput = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.WriteLine();
            Console.Write("[ S ] Save    [ B ] Back     Choice: ");
            var choice = Console.ReadLine()?.Trim().ToUpper();

            if (choice != "S")
            {
                ConsoleHelper.WriteWarning("Cancelled.");
                Wait();
                return;
            }

            if (!int.TryParse(empInput, out var employeeId) || employeeId <= 0)
            {
                ConsoleHelper.WriteError("Invalid Employee ID.");
                Wait();
                continue;
            }

            if (!int.TryParse(projInput, out var projectId) || projectId <= 0)
            {
                ConsoleHelper.WriteError("Invalid Project ID.");
                Wait();
                continue;
            }

            if (!int.TryParse(utilInput, out var utilPercent) || utilPercent < 1 || utilPercent > 100)
            {
                ConsoleHelper.WriteError("Utilisation must be a number between 1 and 100.");
                Wait();
                continue;
            }

            if (!DateOnly.TryParseExact(fromInput, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fromDate))
            {
                ConsoleHelper.WriteError("Invalid From Date. Use DD-MM-YYYY format.");
                Wait();
                continue;
            }

            if (!DateOnly.TryParseExact(toInput, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var toDate))
            {
                ConsoleHelper.WriteError("Invalid To Date. Use DD-MM-YYYY format.");
                Wait();
                continue;
            }

            if (toDate <= fromDate)
            {
                ConsoleHelper.WriteError("End date must be after start date.");
                Wait();
                continue;
            }

            var body = new
            {
                employeeId,
                projectId,
                utilisationPercent = utilPercent,
                fromDate,
                toDate
            };

            var result = await ApiClient.PostAsync<AllocationResultModel>("/api/allocations", body);

            Console.WriteLine();

            if (!result.IsSuccess)
            {
                ConsoleHelper.WriteError(result.Error ?? "Failed to create allocation.");
                ConsoleHelper.WriteWarning("  Press any key to try again.");
                Wait();
                continue;
            }

            var r = result.Data!;
            ConsoleHelper.WriteSuccess($"  Allocation created! (ID: {r.AllocationId})");
            ConsoleHelper.WriteInfo($"  {r.EmployeeName} → {r.ProjectName} at {r.UtilisationPercent}%");
            ConsoleHelper.WriteInfo($"  Period: {FormatDate(r.FromDate)} to {FormatDate(r.ToDate)}");
            Wait();
            return;
        }
    }

    private static string FormatDate(string isoDate) =>
        DateOnly.TryParse(isoDate, out var d) ? d.ToString("dd-MM-yyyy") : isoDate;

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..(max - 1)] + "…";
}
