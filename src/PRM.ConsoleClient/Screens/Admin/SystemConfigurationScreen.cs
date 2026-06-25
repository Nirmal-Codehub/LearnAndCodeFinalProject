using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin;

public class SystemConfigurationScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("SYSTEM CONFIGURATION");

            var result = await ApiClient.GetAsync<SystemConfigModel>("/api/config");

            if (!result.IsSuccess)
            {
                ConsoleHelper.WriteError(result.Error ?? "Failed to load configuration.");
                Wait();
                return;
            }

            var cfg = result.Data!;

            Console.WriteLine("  Current Settings:");
            Console.WriteLine($"  LLM Provider        :  {cfg.LlmProvider}");
            Console.WriteLine($"  LLM API Key         :  {cfg.LlmApiKeyMasked}");
            Console.WriteLine($"  Scheduler Interval  :  {cfg.SchedulerIntervalHours} hour(s)");
            Console.WriteLine($"  Max Weekly Hours    :  {cfg.MaxWeeklyHours}");
            Console.WriteLine();
            ConsoleHelper.DrawDivider();
            Console.WriteLine("1. Update LLM API Key");
            Console.WriteLine("2. Change LLM Provider  (Gemini / Groq / Gemma)");
            Console.WriteLine("3. Update Scheduler Interval");
            Console.WriteLine("4. Update Max Weekly Hours");
            Console.WriteLine("5. Back");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1": await UpdateApiKeyAsync(); break;
                case "2": await UpdateProviderAsync(cfg.LlmProvider); break;
                case "3": await UpdateSchedulerIntervalAsync(cfg.SchedulerIntervalHours); break;
                case "4": await UpdateMaxWeeklyHoursAsync(cfg.MaxWeeklyHours); break;
                case "5": return;
                default:
                    ConsoleHelper.WriteError("Invalid option.");
                    Wait();
                    break;
            }
        }
    }

    private async Task UpdateApiKeyAsync()
    {
        Console.WriteLine();
        Console.Write("  New API Key: ");
        var key = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(key))
        {
            ConsoleHelper.WriteError("API key cannot be empty.");
            Wait();
            return;
        }

        var result = await ApiClient.PutAsync<object>("/api/config/llm-api-key", new { apiKey = key });
        Console.WriteLine();
        if (result.IsSuccess) ConsoleHelper.WriteSuccess("  API key updated successfully.");
        else ConsoleHelper.WriteError(result.Error ?? "Update failed.");
        Wait();
    }

    private async Task UpdateProviderAsync(string current)
    {
        Console.WriteLine();
        Console.WriteLine($"  Current provider: {current}");
        Console.WriteLine("  (1) Gemini   (2) Groq   (3) Gemma");
        Console.Write("  Select: ");

        var choice = Console.ReadLine()?.Trim();
        var provider = choice switch
        {
            "1" => "Gemini",
            "2" => "Groq",
            "3" => "Gemma",
            _   => string.Empty
        };

        if (string.IsNullOrWhiteSpace(provider))
        {
            ConsoleHelper.WriteError("Invalid selection. Enter 1 for Gemini, 2 for Groq, or 3 for Gemma.");
            Wait();
            return;
        }

        var result = await ApiClient.PutAsync<object>("/api/config/llm-provider", new { provider });
        Console.WriteLine();
        if (result.IsSuccess) ConsoleHelper.WriteSuccess($"  Provider updated to {provider}.");
        else ConsoleHelper.WriteError(result.Error ?? "Update failed.");
        Wait();
    }

    private async Task UpdateSchedulerIntervalAsync(int current)
    {
        Console.WriteLine();
        Console.WriteLine($"  Current interval: {current} hour(s)");
        Console.Write("  New interval (1-168 hours): ");

        var input = Console.ReadLine()?.Trim();
        if (!int.TryParse(input, out var hours) || hours < 1 || hours > 168)
        {
            ConsoleHelper.WriteError("Enter a whole number between 1 and 168.");
            Wait();
            return;
        }

        var result = await ApiClient.PutAsync<object>("/api/config/scheduler-interval", new { value = hours });
        Console.WriteLine();
        if (result.IsSuccess) ConsoleHelper.WriteSuccess($"  Scheduler interval updated to {hours} hour(s).");
        else ConsoleHelper.WriteError(result.Error ?? "Update failed.");
        Wait();
    }

    private async Task UpdateMaxWeeklyHoursAsync(int current)
    {
        Console.WriteLine();
        Console.WriteLine($"  Current max weekly hours: {current}");
        Console.Write("  New max weekly hours (1-80): ");

        var input = Console.ReadLine()?.Trim();
        if (!int.TryParse(input, out var hours) || hours < 1 || hours > 80)
        {
            ConsoleHelper.WriteError("Enter a whole number between 1 and 80.");
            Wait();
            return;
        }

        var result = await ApiClient.PutAsync<object>("/api/config/max-weekly-hours", new { value = hours });
        Console.WriteLine();
        if (result.IsSuccess) ConsoleHelper.WriteSuccess($"  Max weekly hours updated to {hours}.");
        else ConsoleHelper.WriteError(result.Error ?? "Update failed.");
        Wait();
    }
}
