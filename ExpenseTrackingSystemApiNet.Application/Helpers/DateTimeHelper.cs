namespace ExpenseTrackingSystemApiNet.Application.Helpers;

public static class DateTimeHelper
{
    public static DateTime GetCurrentUtcTime() => DateTime.UtcNow;

    public static (int month, int year) GetCurrentMonthYear()
    {
        var now = DateTime.UtcNow;
        return (now.Month, now.Year);
    }

    public static int GetDaysInMonth(int month, int year) => DateTime.DaysInMonth(year, month);

    public static bool IsValidMonth(int month) => month >= 1 && month <= 12;
}
