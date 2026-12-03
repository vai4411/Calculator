using Calculator.ConsoleApp.Validation;

namespace Calculator.ConsoleApp.Tests.Validation;

public class ValidationResultTests
{
    [Fact]
    public void Success_IsValid_WithValueAndNoError()
    {
        var result = ValidationResult<int>.Success(42);

        Assert.True(result.IsValid);
        Assert.Equal(42, result.Value);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void Failure_IsInvalid_WithErrorMessage()
    {
        var result = ValidationResult<int>.Failure("Bad input.");

        Assert.False(result.IsValid);
        Assert.Equal("Bad input.", result.ErrorMessage);
    }

    [Fact]
    public void Failure_ReadingValue_ThrowsInvalidOperationException()
    {
        var result = ValidationResult<int>.Failure("Bad input.");

        Assert.Throws<InvalidOperationException>(() => result.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Failure_WithoutMessage_ThrowsArgumentException(string message)
    {
        Assert.Throws<ArgumentException>(() => ValidationResult<int>.Failure(message));
    }
}
