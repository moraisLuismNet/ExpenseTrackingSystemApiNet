using ExpenseTrackingSystemApiNet.Application.DTOs.Budget;
using ExpenseTrackingSystemApiNet.Application.DTOs.Common;

namespace ExpenseTrackingSystemApiNet.Application.Interfaces;

public interface IBudgetService
{
    Task<ApiResponse<BudgetDto>> GetByIdAsync(string monthYear, string userEmail);
    Task<ApiResponse<IEnumerable<BudgetDto>>> GetByUserAsync(string userEmail);
    Task<ApiResponse<BudgetDto>> CreateAsync(CreateBudgetDto dto, string userEmail);
    Task<ApiResponse<BudgetDto>> UpdateAsync(string monthYear, UpdateBudgetDto dto, string userEmail);
    Task<ApiResponse<object>> DeleteAsync(string monthYear, string userEmail);
    Task<ApiResponse<BudgetDto>> GetCurrentMonthBudgetAsync(string userEmail);
}
