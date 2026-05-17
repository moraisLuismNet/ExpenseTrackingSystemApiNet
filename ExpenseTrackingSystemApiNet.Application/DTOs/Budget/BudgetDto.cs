namespace ExpenseTrackingSystemApiNet.Application.DTOs.Budget;

public class BudgetDto
{
    public string MonthYear { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal SpentAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public bool IsOverBudget { get; set; }
    public decimal Total { get; set; }
    public decimal PercentSpent { get; set; }
    public decimal PercentPending { get; set; }
}

public class CreateBudgetDto
{
    public decimal Amount { get; set; }
    public int Month { get; set; } = DateTime.UtcNow.Month;
    public int Year { get; set; } = DateTime.UtcNow.Year;
}

public class UpdateBudgetDto
{
    public decimal Amount { get; set; }
    public int Month { get; set; } = DateTime.UtcNow.Month;
    public int Year { get; set; } = DateTime.UtcNow.Year;
}
