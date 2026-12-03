using System.Globalization;
using Calculator.ConsoleApp.Validation;
using Calculator.Core.Operations;
using Calculator.Core.Services;

namespace Calculator.ConsoleApp.Tests.Validation;

public class InputValidatorTests
{
    private readonly InputValidator _validator = new(new OperationRegistry(
    [
        new AdditionOperation(),
        new SubtractionOperation(),
        new MultiplicationOperation(),
        new DivisionOperation(),
    ]));

    // ---------- Numbers ----------

    public static TheoryData<string, decimal> ValidNumbers => new()
    {
        { "12", 12m },
        { "-12", -12m },
        { "+12", 12m },
        { "0", 0m },
        { "3.75", 3.75m },
        { "-0.5", -0.5m },
        { ".5", 0.5m },
        { "5.", 5m },
        { "  42  ", 42m },
        { "\t7\t", 7m },
        { "79228162514264337593543950335", decimal.MaxValue },
        { "-79228162514264337593543950335", decimal.MinValue },
    };

    [Theory]
    [MemberData(nameof(ValidNumbers))]
    public void ValidateNumber_ValidInput_ReturnsParsedNumber(string input, decimal expected)
    {
        var result = _validator.ValidateNumber(input);

        Assert.True(result.IsValid, result.ErrorMessage);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateNumber_EmptyInput_AsksForANumber(string? input)
    {
        var result = _validator.ValidateNumber(input);

        Assert.False(result.IsValid);
        Assert.Equal("Please enter a number.", result.ErrorMessage);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("12abc")]
    [InlineData("1.2.3")]
    [InlineData("--5")]
    [InlineData("5-")]
    [InlineData("1e5")]
    [InlineData("(5)")]
    [InlineData("$5")]
    [InlineData("1 000")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-")]
    [InlineData(".")]
    public void ValidateNumber_NotANumber_ReturnsError(string input)
    {
        var result = _validator.ValidateNumber(input);

        Assert.False(result.IsValid);
        Assert.Equal($"'{input}' is not a valid number.", result.ErrorMessage);
    }

    [Theory]
    [InlineData("1,5")]
    [InlineData("1,000")]
    public void ValidateNumber_WithComma_ExplainsDecimalSeparator(string input)
    {
        var result = _validator.ValidateNumber(input);

        Assert.False(result.IsValid);
        Assert.Contains("Use '.' as the decimal separator", result.ErrorMessage);
    }

    [Theory]
    [InlineData("79228162514264337593543950336")]
    [InlineData("-99999999999999999999999999999999")]
    public void ValidateNumber_OutOfRange_ReportsTooLarge(string input)
    {
        var result = _validator.ValidateNumber(input);

        Assert.False(result.IsValid);
        Assert.StartsWith($"'{input}' is too large.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateNumber_ErrorMessage_ShowsTrimmedInput()
    {
        var result = _validator.ValidateNumber("  abc  ");

        Assert.Equal("'abc' is not a valid number.", result.ErrorMessage);
    }

    [Theory]
    [InlineData("de-DE")] // uses ',' as decimal separator
    [InlineData("fr-FR")]
    [InlineData("en-US")]
    public void ValidateNumber_IgnoresMachineCulture(string cultureName)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(cultureName);

            Assert.Equal(1.5m, _validator.ValidateNumber("1.5").Value);
            Assert.False(_validator.ValidateNumber("1,5").IsValid);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    // ---------- Operators ----------

    [Theory]
    [InlineData("+", "+")]
    [InlineData("-", "-")]
    [InlineData("*", "*")]
    [InlineData("/", "/")]
    [InlineData("  /  ", "/")]
    public void ValidateOperator_SupportedOperator_ReturnsTrimmedSymbol(string input, string expected)
    {
        var result = _validator.ValidateOperator(input);

        Assert.True(result.IsValid, result.ErrorMessage);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ValidateOperator_EmptyInput_AsksForOperatorAndListsOptions(string? input)
    {
        var result = _validator.ValidateOperator(input);

        Assert.False(result.IsValid);
        Assert.Equal("Please enter an operator (+, -, *, /).", result.ErrorMessage);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("x")]
    [InlineData("plus")]
    [InlineData("++")]
    [InlineData("+ -")]
    public void ValidateOperator_UnsupportedOperator_ReturnsErrorListingOptions(string input)
    {
        var result = _validator.ValidateOperator(input);

        Assert.False(result.IsValid);
        Assert.Equal($"'{input}' is not a supported operator. Use one of: +, -, *, /.", result.ErrorMessage);
    }

    [Fact]
    public void SupportedOperators_MatchesRegistry()
    {
        Assert.Equal(["+", "-", "*", "/"], _validator.SupportedOperators);
    }

    [Fact]
    public void Constructor_NullRegistry_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new InputValidator(null!));
    }
}
