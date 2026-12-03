using Calculator.Core.Exceptions;
using Calculator.Core.Operations;

namespace Calculator.Core.Tests.Operations;

public class SubtractionOperationTests
{
    private readonly SubtractionOperation _operation = new();

    public static TheoryData<decimal, decimal, decimal> Cases => new()
    {
        { 5m, 3m, 2m },
        { 3m, 5m, -2m },
        { -2m, -3m, 1m },
        { 0m, 0m, 0m },
        { 0.3m, 0.1m, 0.2m },
    };

    [Fact]
    public void Symbol_IsMinus() => Assert.Equal("-", _operation.Symbol);

    [Fact]
    public void Name_IsSubtraction() => Assert.Equal("subtraction", _operation.Name);

    [Theory]
    [MemberData(nameof(Cases))]
    public void Execute_ReturnsDifference(decimal left, decimal right, decimal expected)
    {
        Assert.Equal(expected, _operation.Execute(left, right));
    }

    [Fact]
    public void Execute_WhenResultTooSmall_ThrowsCalculationOverflowException()
    {
        var ex = Assert.Throws<CalculationOverflowException>(
            () => _operation.Execute(decimal.MinValue, 1m));

        Assert.Equal("subtraction", ex.OperationName);
    }
}
