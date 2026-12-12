using Cronos;

namespace JobScheduler.Services;

public class CronService
{
    public DateTime? GetNextOccurrence(
        string cronExpression,
        string timeZoneId)
    {
        var expression = CronExpression.Parse(
            cronExpression,
            CronFormat.Standard
        );

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
            timeZoneId
        );

        var nextOccurrence = expression.GetNextOccurrence(
            DateTime.UtcNow,
            timeZone
        );

        return nextOccurrence;
    }
}