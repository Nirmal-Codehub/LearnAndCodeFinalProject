using PRM.Application.Common.Interfaces.Infrastructure;

namespace PRM.Infrastructure.Security;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateOnly TodayUtc => DateOnly.FromDateTime(DateTime.UtcNow);
}
