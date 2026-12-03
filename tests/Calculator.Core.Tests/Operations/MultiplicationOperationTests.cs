using Calculator.Core.Exceptions;
using Calculator.Core.Operations;

namespace Calculator.Core.Tests.Operations;

public class MultiplicationOperationTests
{
    private readonly MultiplicationOperation _operation = new();

    public static TheoryData<decimal, decimal, decimal> Cases => new()
    {
        { 4m, 3m, 12m },
        { -4m, 3m, -12m },
        { -4m, -3m, 12m },
        { 123.45m, 0m, 0m },
        { 1.5m, 0.2m, 0.3m },
    };

    [Fact]
    public void Symbol_IsAsterisk() => Assert.Equal("*", _operation.Symbol);

    [Fact]
    public void Name_IsMultiplication() => Assert.Equal("multiplication", _operation.Name);

    [Theory]
    [MemberData(nameof(Cases))]
    public void Execute_ReturnsProduct(decimal left, decimal right, decimal expected)
    {
        Assert.Equal(expected, _operation.Execute(left, right));
    }

    [Fact]
    public void Execute_WhenResultTooLarge_ThrowsCalculationOverflowException()
    {
        var ex = Assert.Throws<CalculationOverflowException>(
            () => _operation.Execute(decimal.MaxValue, 2m));

        Assert.Equal("multiplication", ex.OperationName);
    }
}
