namespace PRM.Application.Common.Interfaces.Services;

public interface ISystemConfigService
{
    Task<SystemConfigSnapshot> GetAllAsync();
    Task UpdateLlmApiKeyAsync(string apiKey, int updatedByUserId);
    Task UpdateLlmProviderAsync(string provider, int updatedByUserId);
    Task UpdateSchedulerIntervalAsync(int hours, int updatedByUserId);
    Task UpdateMaxWeeklyHoursAsync(int hours, int updatedByUserId);
    Task<int> GetMaxWeeklyHoursAsync();
    Task<string> GetLlmProviderAsync();
    Task<string> GetLlmApiKeyAsync();
    Task<int> GetSchedulerIntervalHoursAsync();
}

public record SystemConfigSnapshot(
    string LlmProvider,
    string LlmApiKeyMasked,
    int SchedulerIntervalHours,
    int MaxWeeklyHours
);
