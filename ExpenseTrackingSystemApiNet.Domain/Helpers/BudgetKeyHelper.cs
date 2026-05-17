namespace ExpenseTrackingSystemApiNet.Domain.Helpers;

public static class BudgetKeyHelper
{
    public static string Generate(int month, int year)
    {
        return $"{year}-{month:D2}";
    }

    public static string GenerateCurrent()
    {
        var now = DateTime.UtcNow;
        return Generate(now.Month, now.Year);
    }

    public static (int Month, int Year) Parse(string monthYear)
    {
        var parts = monthYear.Split('-');
        return (int.Parse(parts[1]), int.Parse(parts[0]));
    }
}
