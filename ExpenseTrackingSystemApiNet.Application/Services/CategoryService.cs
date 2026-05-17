using AutoMapper;
using ExpenseTrackingSystemApiNet.Application.DTOs.Category;
using ExpenseTrackingSystemApiNet.Application.DTOs.Common;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;

namespace ExpenseTrackingSystemApiNet.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IExpenseRepository _expenseRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(ICategoryRepository categoryRepository, IExpenseRepository expenseRepository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _expenseRepository = expenseRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllAsync(string userEmail)
    {
        var categories = await _categoryRepository.GetAllAsync(userEmail);
        var expenses = await _expenseRepository.GetAllAsync(userEmail);
        var counts = expenses.GroupBy(e => e.CategoryId)
                             .ToDictionary(g => g.Key, g => g.Count());

        var dtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);
        foreach (var dto in dtos)
            dto.ExpenseCount = counts.GetValueOrDefault(dto.Id);
        return ApiResponse<IEnumerable<CategoryDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<CategoryDto>> GetByIdAsync(int id, string userEmail)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null || category.UserEmail != userEmail)
            return ApiResponse<CategoryDto>.Fail("Category not found");

        var expenses = await _expenseRepository.GetAllAsync(userEmail);
        var dto = _mapper.Map<CategoryDto>(category);
        dto.ExpenseCount = expenses.Count(e => e.CategoryId == dto.Id);
        return ApiResponse<CategoryDto>.Ok(dto);
    }

    public async Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryDto dto, string userEmail)
    {
        var exists = await _categoryRepository.ExistsByNameAsync(dto.Name, userEmail);
        if (exists)
            return ApiResponse<CategoryDto>.Fail("A category with this name already exists");

        var category = _mapper.Map<Category>(dto);
        category.UserEmail = userEmail;
        category.CreatedAt = DateTime.UtcNow;

        await _categoryRepository.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        var result = _mapper.Map<CategoryDto>(category);
        return ApiResponse<CategoryDto>.Ok(result, "Category created successfully");
    }

    public async Task<ApiResponse<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto, string userEmail)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null || category.UserEmail != userEmail)
            return ApiResponse<CategoryDto>.Fail("Category not found");

        _mapper.Map(dto, category);
        await _categoryRepository.UpdateAsync(category);
        await _unitOfWork.SaveChangesAsync();

        var result = _mapper.Map<CategoryDto>(category);
        return ApiResponse<CategoryDto>.Ok(result, "Category updated successfully");
    }

    public async Task<ApiResponse<object>> DeleteAsync(int id, string userEmail)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null || category.UserEmail != userEmail)
            return ApiResponse<object>.Fail("Category not found");

        await _categoryRepository.DeleteAsync(category);
        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<object>.Ok(new { }, "Category deleted successfully");
    }
}
