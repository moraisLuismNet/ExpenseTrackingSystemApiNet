using ExpenseTrackingSystemApiNet.Application.DTOs.Common;
using Xunit;

namespace ExpenseTrackingSystemApiNet.IntegrationTests;

public class ExpensesApiTests
{
    [Fact]
    public void TestProject_CanReferenceDomainLayer()
    {
        var entity = new ExpenseTrackingSystemApiNet.Domain.Entities.Expense
        {
            Id = Guid.NewGuid(),
            Description = "Test",
            Amount = 100,
            Date = DateTime.UtcNow
        };

        Assert.NotNull(entity);
        Assert.Equal("Test", entity.Description);
    }

    [Fact]
    public void TestProject_CanReferenceApiResponseType()
    {
        var response = ApiResponse<string>.Ok("test", "Success");
        Assert.True(response.Success);
        Assert.Equal("test", response.Data);
    }

    [Fact]
    public void TestProject_CanReferenceDtoTypes()
    {
        var dto = new ExpenseTrackingSystemApiNet.Application.DTOs.Expense.CreateExpenseDto
        {
            Description = "Integration test",
            Amount = 50.00m,
            Date = DateTime.UtcNow,
            CategoryId = 1
        };

        Assert.NotNull(dto);
        Assert.Equal("Integration test", dto.Description);
        Assert.Equal(50.00m, dto.Amount);
    }
}
