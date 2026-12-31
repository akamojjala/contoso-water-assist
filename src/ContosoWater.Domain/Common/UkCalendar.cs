namespace ContosoWater.Domain.Common;

/// <summary>
/// "Today" for a UK water company. Servers run on UTC, and for half the year that is an hour behind UK time, so a
/// deadline checked with DateTime.UtcNow would be a day out between midnight and 1 am.
/// </summary>
public static class UkCalendar
{
    private static readonly TimeZoneInfo London = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

    public static DateOnly DateAt(DateTimeOffset moment) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, London).DateTime);
}
