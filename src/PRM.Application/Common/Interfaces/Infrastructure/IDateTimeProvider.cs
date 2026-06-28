namespace PRM.Application.Common.Interfaces.Infrastructure;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    DateOnly TodayUtc { get; }
}
