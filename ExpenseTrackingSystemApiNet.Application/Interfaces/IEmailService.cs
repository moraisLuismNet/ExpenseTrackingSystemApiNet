using ExpenseTrackingSystemApiNet.Application.DTOs.Auth;
using ExpenseTrackingSystemApiNet.Application.DTOs.Common;

namespace ExpenseTrackingSystemApiNet.Application.Interfaces;

public interface IEmailService
{
    Task SendBudgetWarningEmailAsync(string to, string categoryName, decimal budgetAmount, decimal totalSpent);
}
