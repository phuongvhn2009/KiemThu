namespace QuanLySanBai.Tests.Utilities;

public static class VietnamClock
{
    private static readonly TimeSpan UtcPlus7 = TimeSpan.FromHours(7);

    public static DateTime Now => DateTime.UtcNow.Add(UtcPlus7);
    public static DateOnly Today => DateOnly.FromDateTime(Now);
    public static DateOnly Tomorrow => Today.AddDays(1);
    public static DateOnly DaysFromToday(int days) => Today.AddDays(days);
}
