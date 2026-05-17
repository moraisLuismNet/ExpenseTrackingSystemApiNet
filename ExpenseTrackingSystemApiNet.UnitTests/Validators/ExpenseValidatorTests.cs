using ExpenseTrackingSystemApiNet.Application.DTOs.Expense;
using ExpenseTrackingSystemApiNet.Application.Validators;
using Xunit;

namespace ExpenseTrackingSystemApiNet.UnitTests.Validators;

public class ExpenseValidatorTests
{
    [Fact]
    public void CreateExpenseValidator_ValidData_PassesValidation()
    {
        var validator = new CreateExpenseValidator();
        var dto = new CreateExpenseDto
        {
            Description = "Grocery shopping",
            Amount = 150.75m,
            Date = DateTime.UtcNow,
            CategoryId = 1
        };

        var result = validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateExpenseValidator_EmptyDescription_FailsValidation()
    {
        var validator = new CreateExpenseValidator();
        var dto = new CreateExpenseDto
        {
            Description = "",
            Amount = 100,
            Date = DateTime.UtcNow,
            CategoryId = 1
        };

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Description");
    }

    [Fact]
    public void CreateExpenseValidator_NegativeAmount_FailsValidation()
    {
        var validator = new CreateExpenseValidator();
        var dto = new CreateExpenseDto
        {
            Description = "Test",
            Amount = -50,
            Date = DateTime.UtcNow,
            CategoryId = 1
        };

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Amount");
    }

    [Fact]
    public void CreateExpenseValidator_ZeroAmount_FailsValidation()
    {
        var validator = new CreateExpenseValidator();
        var dto = new CreateExpenseDto
        {
            Description = "Test",
            Amount = 0,
            Date = DateTime.UtcNow,
            CategoryId = 1
        };

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Amount");
    }

    [Fact]
    public void CreateExpenseValidator_EmptyCategoryId_FailsValidation()
    {
        var validator = new CreateExpenseValidator();
        var dto = new CreateExpenseDto
        {
            Description = "Test",
            Amount = 100,
            Date = DateTime.UtcNow,
            CategoryId = 0
        };

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "CategoryId");
    }

    [Fact]
    public void UpdateExpenseValidator_ValidData_PassesValidation()
    {
        var validator = new UpdateExpenseValidator();
        var dto = new UpdateExpenseDto
        {
            Description = "Updated expense",
            Amount = 200,
            Date = DateTime.UtcNow,
            CategoryId = 1
        };

        var result = validator.Validate(dto);

        Assert.True(result.IsValid);
    }
}
