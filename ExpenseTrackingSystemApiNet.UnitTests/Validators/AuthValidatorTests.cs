using ExpenseTrackingSystemApiNet.Application.DTOs.Auth;
using ExpenseTrackingSystemApiNet.Application.Validators;
using Xunit;

namespace ExpenseTrackingSystemApiNet.UnitTests.Validators;

public class AuthValidatorTests
{
    [Fact]
    public void RegisterValidator_ValidData_Passes()
    {
        var validator = new RegisterValidator();
        var dto = new RegisterDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Password = "Password123",
            ConfirmPassword = "Password123"
        };

        var result = validator.Validate(dto);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void RegisterValidator_WeakPassword_Fails()
    {
        var validator = new RegisterValidator();
        var dto = new RegisterDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Password = "weak",
            ConfirmPassword = "weak"
        };

        var result = validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Password");
    }

    [Fact]
    public void RegisterValidator_PasswordsDoNotMatch_Fails()
    {
        var validator = new RegisterValidator();
        var dto = new RegisterDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Password = "Password123",
            ConfirmPassword = "DifferentPass1"
        };

        var result = validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "ConfirmPassword");
    }

    [Fact]
    public void RegisterValidator_InvalidEmail_Fails()
    {
        var validator = new RegisterValidator();
        var dto = new RegisterDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "not-an-email",
            Password = "Password123",
            ConfirmPassword = "Password123"
        };

        var result = validator.Validate(dto);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Email");
    }

    [Fact]
    public void LoginValidator_ValidData_Passes()
    {
        var validator = new LoginValidator();
        var dto = new LoginDto
        {
            Email = "john@example.com",
            Password = "Password123"
        };

        var result = validator.Validate(dto);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void LoginValidator_EmptyEmail_Fails()
    {
        var validator = new LoginValidator();
        var dto = new LoginDto
        {
            Email = "",
            Password = "Password123"
        };

        var result = validator.Validate(dto);
        Assert.False(result.IsValid);
    }
}
