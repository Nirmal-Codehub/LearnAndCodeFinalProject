using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Entities;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.SystemConfig;

public class SystemConfigService : ISystemConfigService
{
    private readonly ISystemConfigurationRepository _repository;
    private readonly IDateTimeProvider _dateTimeProvider;

    private const string KeyLlmProvider = "LLMProvider";
    private const string KeyLlmApiKey = "LLMApiKey";
    private const string KeySchedulerInterval = "SchedulerInterval";
    private const string KeyMaxWeeklyHours = "MaxWeeklyHours";

    public SystemConfigService(
        ISystemConfigurationRepository repository,
        IDateTimeProvider dateTimeProvider)
    {
        _repository = repository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<SystemConfigSnapshot> GetAllAsync()
    {
        var provider = await _repository.GetValueAsync(KeyLlmProvider) ?? "Gemini";
        var apiKey = await _repository.GetValueAsync(KeyLlmApiKey) ?? "";
        var schedulerStr = await _repository.GetValueAsync(KeySchedulerInterval) ?? "4";
        var maxHoursStr = await _repository.GetValueAsync(KeyMaxWeeklyHours) ?? "40";

        var maskedKey = string.IsNullOrWhiteSpace(apiKey)
            ? "(not set)"
            : apiKey.Length <= 8
                ? new string('*', apiKey.Length)
                : apiKey[..4] + new string('*', Math.Min(apiKey.Length - 4, 28));

        return new SystemConfigSnapshot(
            provider,
            maskedKey,
            int.TryParse(schedulerStr, out var s) ? s : 4,
            int.TryParse(maxHoursStr, out var m) ? m : 40
        );
    }

    public async Task UpdateLlmApiKeyAsync(string apiKey, int updatedByUserId) =>
        await SetValueAsync(KeyLlmApiKey, apiKey, updatedByUserId);

    public async Task UpdateLlmProviderAsync(string provider, int updatedByUserId) =>
        await SetValueAsync(KeyLlmProvider, provider, updatedByUserId);

    public async Task UpdateSchedulerIntervalAsync(int hours, int updatedByUserId) =>
        await SetValueAsync(KeySchedulerInterval, hours.ToString(), updatedByUserId);

    public async Task UpdateMaxWeeklyHoursAsync(int hours, int updatedByUserId) =>
        await SetValueAsync(KeyMaxWeeklyHours, hours.ToString(), updatedByUserId);

    public async Task<int> GetMaxWeeklyHoursAsync()
    {
        var value = await _repository.GetValueAsync(KeyMaxWeeklyHours);
        return int.TryParse(value, out var h) ? h : 40;
    }

    public async Task<string> GetLlmProviderAsync() =>
        await _repository.GetValueAsync(KeyLlmProvider) ?? "Gemini";

    public async Task<string> GetLlmApiKeyAsync() =>
        await _repository.GetValueAsync(KeyLlmApiKey) ?? "";

    public async Task<int> GetSchedulerIntervalHoursAsync()
    {
        var value = await _repository.GetValueAsync(KeySchedulerInterval);
        return int.TryParse(value, out var h) ? h : 4;
    }

    private async Task SetValueAsync(string key, string value, int updatedByUserId)
    {
        var config = await _repository.GetByKeyAsync(key);
        var now = _dateTimeProvider.UtcNow;

        if (config == null)
        {
            await _repository.AddAsync(new SystemConfiguration
            {
                Key = key,
                Value = value,
                UpdatedAt = now,
                UpdatedById = updatedByUserId
            });
        }
        else
        {
            config.Value = value;
            config.UpdatedAt = now;
            config.UpdatedById = updatedByUserId;
            await _repository.UpdateAsync(config);
        }

        await _repository.SaveChangesAsync();
    }
}
