namespace ExpenseTrackingSystemApiNet.Application.DTOs.Expense;

public class ExpenseDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalMonth { get; set; }
    public decimal TotalCategory { get; set; }
}

public class CreateExpenseDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public int CategoryId { get; set; }
}

public class UpdateExpenseDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int CategoryId { get; set; }
}

public class ExpenseSummaryDto
{
    public decimal TotalAmount { get; set; }
    public int TotalCount { get; set; }
    public decimal AveragePerDay { get; set; }
    public Dictionary<string, decimal> ByCategory { get; set; } = new();
}

public class MonthlySummaryDto
{
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal TotalAmount { get; set; }
    public int TotalCount { get; set; }
    public decimal? BudgetAmount { get; set; }
    public decimal? RemainingBudget { get; set; }
    public bool IsOverBudget { get; set; }
    public Dictionary<string, decimal> ByCategory { get; set; } = new();
}

public class ExpenseMonthDto
{
    public int Month { get; set; }
    public int Year { get; set; }
}
