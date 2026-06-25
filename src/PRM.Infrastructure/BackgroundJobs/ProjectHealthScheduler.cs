using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.Infrastructure.BackgroundJobs;

public class ProjectHealthScheduler : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ProjectHealthScheduler> _logger;

    public ProjectHealthScheduler(IServiceProvider serviceProvider, ILogger<ProjectHealthScheduler> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Project Health Scheduler started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            await RunJobsAsync();

            var intervalHours = await GetIntervalHoursAsync();
            _logger.LogInformation("Next scheduler run in {Hours} hour(s).", intervalHours);

            await Task.Delay(TimeSpan.FromHours(intervalHours), stoppingToken);
        }
    }

    private async Task RunJobsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        try
        {
            var healthService = scope.ServiceProvider.GetRequiredService<IProjectHealthService>();
            var timesheetService = scope.ServiceProvider.GetRequiredService<ITimesheetService>();

            await healthService.RecalculateAllAsync();
            await timesheetService.MarkMissedTimesheetsAsync();

            _logger.LogInformation("Scheduler jobs completed at {Time}.", DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Scheduler job failed at {Time}.", DateTime.UtcNow);
        }
    }

    private async Task<int> GetIntervalHoursAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var configService = scope.ServiceProvider.GetRequiredService<ISystemConfigService>();
        return await configService.GetSchedulerIntervalHoursAsync();
    }
}
