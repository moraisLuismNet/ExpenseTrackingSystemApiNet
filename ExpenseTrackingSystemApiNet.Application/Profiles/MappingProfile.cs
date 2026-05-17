using AutoMapper;
using ExpenseTrackingSystemApiNet.Application.DTOs.Budget;
using ExpenseTrackingSystemApiNet.Application.DTOs.Category;
using ExpenseTrackingSystemApiNet.Application.DTOs.Expense;
using ExpenseTrackingSystemApiNet.Domain.Entities;

namespace ExpenseTrackingSystemApiNet.Application.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Expense, ExpenseDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name));

        CreateMap<CreateExpenseDto, Expense>();
        CreateMap<UpdateExpenseDto, Expense>();

        CreateMap<Category, CategoryDto>();

        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();

        CreateMap<Budget, BudgetDto>()
            .ForMember(d => d.SpentAmount, o => o.Ignore())
            .ForMember(d => d.RemainingAmount, o => o.Ignore())
            .ForMember(d => d.IsOverBudget, o => o.Ignore())
            .ForMember(d => d.Total, o => o.Ignore())
            .ForMember(d => d.PercentSpent, o => o.Ignore())
            .ForMember(d => d.PercentPending, o => o.Ignore());

        CreateMap<CreateBudgetDto, Budget>();
        CreateMap<UpdateBudgetDto, Budget>();

        CreateMap<User, DTOs.Auth.UserInfoDto>();
    }
}
