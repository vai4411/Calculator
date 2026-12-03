using Calculator.Core.Exceptions;
using Calculator.Core.Operations;

namespace Calculator.Core.Tests.Operations;

public class AdditionOperationTests
{
    private readonly AdditionOperation _operation = new();

    public static TheoryData<decimal, decimal, decimal> Cases => new()
    {
        { 2m, 3m, 5m },
        { -2m, -3m, -5m },
        { -2m, 3m, 1m },
        { 0m, 0m, 0m },
        { 0.1m, 0.2m, 0.3m },
        { decimal.MaxValue, 0m, decimal.MaxValue },
    };

    [Fact]
    public void Symbol_IsPlus() => Assert.Equal("+", _operation.Symbol);

    [Fact]
    public void Name_IsAddition() => Assert.Equal("addition", _operation.Name);

    [Theory]
    [MemberData(nameof(Cases))]
    public void Execute_ReturnsSum(decimal left, decimal right, decimal expected)
    {
        Assert.Equal(expected, _operation.Execute(left, right));
    }

    [Fact]
    public void Execute_WhenResultTooLarge_ThrowsCalculationOverflowException()
    {
        var ex = Assert.Throws<CalculationOverflowException>(
            () => _operation.Execute(decimal.MaxValue, 1m));

        Assert.Equal("addition", ex.OperationName);
        Assert.IsType<OverflowException>(ex.InnerException);
    }
}
