namespace ExpenseTrackingSystemApiNet.Domain.Entities;

public class Budget
{
    public string MonthYear { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public decimal Amount { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public bool Warning75Sent { get; set; }
    public bool Warning100Sent { get; set; }
}
