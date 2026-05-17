namespace ExpenseTrackingSystemApiNet.Domain.Entities;

public class Expense
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public string UserEmail { get; set; } = string.Empty;
    public User User { get; set; } = null!;
}
