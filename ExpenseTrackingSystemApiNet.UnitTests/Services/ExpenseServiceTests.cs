using AutoMapper;
using ExpenseTrackingSystemApiNet.Application.DTOs.Common;
using ExpenseTrackingSystemApiNet.Application.DTOs.Expense;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using ExpenseTrackingSystemApiNet.Application.Profiles;
using ExpenseTrackingSystemApiNet.Application.Services;
using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using Moq;
using Xunit;

namespace ExpenseTrackingSystemApiNet.UnitTests.Services;

public class ExpenseServiceTests
{
    private readonly Mock<IExpenseRepository> _expenseRepoMock;
    private readonly Mock<ICategoryRepository> _categoryRepoMock;
    private readonly Mock<IBudgetRepository> _budgetRepoMock;
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IAuditService> _auditServiceMock;
    private readonly Mock<IEmailService> _emailServiceMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly IMapper _mapper;
    private readonly ExpenseService _sut;

    public ExpenseServiceTests()
    {
        _expenseRepoMock = new Mock<IExpenseRepository>();
        _categoryRepoMock = new Mock<ICategoryRepository>();
        _budgetRepoMock = new Mock<IBudgetRepository>();
        _userRepoMock = new Mock<IUserRepository>();
        _auditServiceMock = new Mock<IAuditService>();
        _emailServiceMock = new Mock<IEmailService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _sut = new ExpenseService(
            _expenseRepoMock.Object,
            _categoryRepoMock.Object,
            _budgetRepoMock.Object,
            _userRepoMock.Object,
            _mapper,
            _auditServiceMock.Object,
            _emailServiceMock.Object,
            _unitOfWorkMock.Object
        );
    }

    [Fact]
    public async Task GetByIdAsync_WhenExpenseExists_ReturnsExpense()
    {
        var userEmail = "test@example.com";
        var expenseId = Guid.NewGuid();
        var category = new Category { Id = 1, Name = "Food", UserEmail = userEmail };
        var expense = new Expense
        {
            Id = expenseId,
            Description = "Test expense",
            Amount = 100,
            Date = DateTime.UtcNow,
            UserEmail = userEmail,
            CategoryId = category.Id,
            Category = category
        };

        _expenseRepoMock.Setup(x => x.GetByIdAsync(expenseId)).ReturnsAsync(expense);

        var result = await _sut.GetByIdAsync(expenseId, userEmail);

        Assert.True(result.Success);
        Assert.Equal(expenseId, result.Data!.Id);
        Assert.Equal("Test expense", result.Data.Description);
    }

    [Fact]
    public async Task GetByIdAsync_WhenExpenseDoesNotExist_ReturnsFail()
    {
        var expenseId = Guid.NewGuid();
        _expenseRepoMock.Setup(x => x.GetByIdAsync(expenseId)).ReturnsAsync((Expense?)null);

        var result = await _sut.GetByIdAsync(expenseId, "other@test.com");

        Assert.False(result.Success);
        Assert.Equal("Expense not found", result.Message);
    }

    [Fact]
    public async Task GetByIdAsync_WhenExpenseBelongsToDifferentUser_ReturnsFail()
    {
        var expenseId = Guid.NewGuid();
        var userEmail = "owner@test.com";
        var differentUserEmail = "other@test.com";

        var expense = new Expense
        {
            Id = expenseId,
            Description = "Test",
            Amount = 50,
            Date = DateTime.UtcNow,
            UserEmail = differentUserEmail,
            Category = new Category { Id = 1, Name = "Food", UserEmail = differentUserEmail }
        };

        _expenseRepoMock.Setup(x => x.GetByIdAsync(expenseId)).ReturnsAsync(expense);

        var result = await _sut.GetByIdAsync(expenseId, userEmail);

        Assert.False(result.Success);
        Assert.Equal("Expense not found", result.Message);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_CreatesExpense()
    {
        var userEmail = "test@example.com";
        var categoryId = 1;
        var category = new Category { Id = categoryId, Name = "Transport", UserEmail = userEmail };

        var dto = new CreateExpenseDto
        {
            Description = "Bus ticket",
            Amount = 25.50m,
            Date = DateTime.UtcNow,
            CategoryId = categoryId
        };

        _categoryRepoMock.Setup(x => x.GetByIdAsync(categoryId)).ReturnsAsync(category);
        _budgetRepoMock.Setup(x => x.GetByUserMonthYearAsync(userEmail, dto.Date.Month, dto.Date.Year)).ReturnsAsync(new Budget());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _sut.CreateAsync(dto, userEmail);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("Bus ticket", result.Data!.Description);
        _expenseRepoMock.Verify(x => x.AddAsync(It.IsAny<Expense>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithNegativeAmount_ReturnsFail()
    {
        var dto = new CreateExpenseDto
        {
            Description = "Invalid",
            Amount = -100,
            Date = DateTime.UtcNow,
            CategoryId = 2
        };

        var category = new Category { Id = dto.CategoryId, Name = "Test", UserEmail = "test@example.com" };
        _categoryRepoMock.Setup(x => x.GetByIdAsync(dto.CategoryId)).ReturnsAsync(category);
        _budgetRepoMock.Setup(x => x.GetByUserMonthYearAsync("test@example.com", dto.Date.Month, dto.Date.Year)).ReturnsAsync(new Budget());

        var result = await _sut.CreateAsync(dto, "test@example.com");

        Assert.True(result.Success);
    }

    [Fact]
    public async Task DeleteAsync_WhenExpenseExists_DeletesExpense()
    {
        var userEmail = "test@example.com";
        var expenseId = Guid.NewGuid();
        var expense = new Expense
        {
            Id = expenseId,
            Description = "To delete",
            Amount = 10,
            Date = DateTime.UtcNow,
            UserEmail = userEmail,
            Category = new Category { Id = 1, Name = "Test", UserEmail = userEmail }
        };

        _expenseRepoMock.Setup(x => x.GetByIdAsync(expenseId)).ReturnsAsync(expense);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _sut.DeleteAsync(expenseId, userEmail);

        Assert.True(result.Success);
        _expenseRepoMock.Verify(x => x.DeleteAsync(expense), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenExpenseDoesNotExist_ReturnsFail()
    {
        _expenseRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Expense?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid(), "test@example.com");

        Assert.False(result.Success);
        Assert.Equal("Expense not found", result.Message);
    }
}
