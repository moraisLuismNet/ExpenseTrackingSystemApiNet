using FluentValidation;
using ExpenseTrackingSystemApiNet.Application.DTOs.Budget;

namespace ExpenseTrackingSystemApiNet.Application.Validators;

public class CreateBudgetValidator : AbstractValidator<CreateBudgetDto>
{
    public CreateBudgetValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Budget amount must be greater than zero")
            .LessThanOrEqualTo(999999999.99m).WithMessage("Budget amount exceeds maximum allowed");

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12).WithMessage("Month must be between 1 and 12");

        RuleFor(x => x.Year)
            .GreaterThanOrEqualTo(2020).WithMessage("Year must be 2020 or later")
            .LessThanOrEqualTo(2100).WithMessage("Year must be 2100 or earlier");
    }
}

public class UpdateBudgetValidator : AbstractValidator<UpdateBudgetDto>
{
    public UpdateBudgetValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Budget amount must be greater than zero")
            .LessThanOrEqualTo(999999999.99m).WithMessage("Budget amount exceeds maximum allowed");

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12).WithMessage("Month must be between 1 and 12");

        RuleFor(x => x.Year)
            .GreaterThanOrEqualTo(2020).WithMessage("Year must be 2020 or later")
            .LessThanOrEqualTo(2100).WithMessage("Year must be 2100 or earlier");
    }
}
