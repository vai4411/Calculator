using Calculator.Core.Exceptions;
using Calculator.Core.Operations;

namespace Calculator.Core.Tests.Operations;

public class DivisionOperationTests
{
    private readonly DivisionOperation _operation = new();

    public static TheoryData<decimal, decimal, decimal> Cases => new()
    {
        { 12m, 3m, 4m },
        { 10m, 4m, 2.5m },
        { -12m, 3m, -4m },
        { -12m, -3m, 4m },
        { 0m, 5m, 0m },
        { 1m, 3m, 0.3333333333333333333333333333m },
    };

    public static TheoryData<decimal> ZeroDivisors => new() { 0m, 0.000m };

    [Fact]
    public void Symbol_IsSlash() => Assert.Equal("/", _operation.Symbol);

    [Fact]
    public void Name_IsDivision() => Assert.Equal("division", _operation.Name);

    [Theory]
    [MemberData(nameof(Cases))]
    public void Execute_ReturnsQuotient(decimal left, decimal right, decimal expected)
    {
        Assert.Equal(expected, _operation.Execute(left, right));
    }

    [Theory]
    [MemberData(nameof(ZeroDivisors))]
    public void Execute_WhenDivisorIsZero_ThrowsDivisionByZeroException(decimal zero)
    {
        var ex = Assert.Throws<DivisionByZeroException>(() => _operation.Execute(10m, zero));

        Assert.Equal("Cannot divide by zero.", ex.Message);
    }

    [Fact]
    public void Execute_ZeroDividedByZero_ThrowsDivisionByZeroException()
    {
        Assert.Throws<DivisionByZeroException>(() => _operation.Execute(0m, 0m));
    }

    [Fact]
    public void Execute_WhenResultTooLarge_ThrowsCalculationOverflowException()
    {
        var ex = Assert.Throws<CalculationOverflowException>(
            () => _operation.Execute(decimal.MaxValue, 0.5m));

        Assert.Equal("division", ex.OperationName);
    }
}
