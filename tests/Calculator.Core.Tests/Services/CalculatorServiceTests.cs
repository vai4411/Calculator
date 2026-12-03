using Calculator.Core.Exceptions;
using Calculator.Core.Operations;
using Calculator.Core.Services;
using Calculator.Core.Tests.TestDoubles;

namespace Calculator.Core.Tests.Services;

public class CalculatorServiceTests
{
    private static CalculatorService CreateWithStandardOperations() =>
        new(new OperationRegistry(
        [
            new AdditionOperation(),
            new SubtractionOperation(),
            new MultiplicationOperation(),
            new DivisionOperation(),
        ]));

    [Theory]
    [InlineData(6, "+", 7, 13)]
    [InlineData(6, "-", 7, -1)]
    [InlineData(6, "*", 7, 42)]
    [InlineData(42, "/", 7, 6)]
    public void Calculate_WithStandardOperations_ReturnsExpectedResult(
        int left, string symbol, int right, int expected)
    {
        var calculator = CreateWithStandardOperations();

        Assert.Equal(expected, calculator.Calculate(left, symbol, right));
    }

    [Fact]
    public void Calculate_PassesOperandsToTheSelectedOperation_AndReturnsItsResult()
    {
        var operation = new FakeOperation("^", result: 99m);
        var calculator = new CalculatorService(new OperationRegistry([operation]));

        var result = calculator.Calculate(2.5m, "^", 4m);

        Assert.Equal(99m, result);
        Assert.Equal((2.5m, 4m), operation.LastCall);
    }

    [Fact]
    public void Calculate_DivisionByZero_ThrowsDivisionByZeroException()
    {
        Assert.Throws<DivisionByZeroException>(
            () => CreateWithStandardOperations().Calculate(1m, "/", 0m));
    }

    [Fact]
    public void Calculate_UnknownOperator_ThrowsUnsupportedOperationException()
    {
        var ex = Assert.Throws<UnsupportedOperationException>(
            () => CreateWithStandardOperations().Calculate(1m, "%", 2m));

        Assert.Equal("%", ex.Symbol);
    }

    [Fact]
    public void Calculate_Overflow_ThrowsCalculationOverflowException()
    {
        Assert.Throws<CalculationOverflowException>(
            () => CreateWithStandardOperations().Calculate(decimal.MaxValue, "*", 10m));
    }

    [Fact]
    public void Constructor_NullRegistry_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new CalculatorService(null!));
    }
}
