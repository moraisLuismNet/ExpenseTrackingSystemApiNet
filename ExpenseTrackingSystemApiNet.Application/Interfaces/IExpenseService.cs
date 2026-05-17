using ExpenseTrackingSystemApiNet.Application.DTOs.Common;
using ExpenseTrackingSystemApiNet.Application.DTOs.Expense;

namespace ExpenseTrackingSystemApiNet.Application.Interfaces;

public interface IExpenseService
{
    Task<ApiResponse<ExpenseDto>> GetByIdAsync(Guid id, string userEmail);
    Task<ApiResponse<PagedResponse<ExpenseDto>>> GetAllAsync(string userEmail, int page = 1, int pageSize = 10, int? month = null, int? year = null, int? categoryId = null, string? search = null);
    Task<ApiResponse<ExpenseDto>> CreateAsync(CreateExpenseDto dto, string userEmail);
    Task<ApiResponse<ExpenseDto>> UpdateAsync(Guid id, UpdateExpenseDto dto, string userEmail);
    Task<ApiResponse<object>> DeleteAsync(Guid id, string userEmail);
    Task<ApiResponse<ExpenseSummaryDto>> GetSummaryAsync(string userEmail);
    Task<ApiResponse<MonthlySummaryDto>> GetMonthlySummaryAsync(string userEmail, int month, int year);
    Task<ApiResponse<IEnumerable<ExpenseMonthDto>>> GetMonthsAsync(string userEmail);
}
