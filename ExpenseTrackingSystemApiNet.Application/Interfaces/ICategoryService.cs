using ExpenseTrackingSystemApiNet.Application.DTOs.Category;
using ExpenseTrackingSystemApiNet.Application.DTOs.Common;

namespace ExpenseTrackingSystemApiNet.Application.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllAsync(string userEmail);
    Task<ApiResponse<CategoryDto>> GetByIdAsync(int id, string userEmail);
    Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryDto dto, string userEmail);
    Task<ApiResponse<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto, string userEmail);
    Task<ApiResponse<object>> DeleteAsync(int id, string userEmail);
}
