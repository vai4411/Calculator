using Calculator.Core.Exceptions;

namespace Calculator.Core.Tests.Exceptions;

public class CalculatorExceptionTests
{
    [Fact]
    public void AllDomainExceptions_DeriveFromCalculatorException()
    {
        Assert.IsAssignableFrom<CalculatorException>(new DivisionByZeroException());
        Assert.IsAssignableFrom<CalculatorException>(new UnsupportedOperationException("%"));
        Assert.IsAssignableFrom<CalculatorException>(
            new CalculationOverflowException("addition", new OverflowException()));
    }

    [Fact]
    public void UnsupportedOperationException_ExposesSymbolAndMessage()
    {
        var ex = new UnsupportedOperationException("%");

        Assert.Equal("%", ex.Symbol);
        Assert.Equal("The operation '%' is not supported.", ex.Message);
    }

    [Fact]
    public void CalculationOverflowException_ExposesOperationAndMessage()
    {
        var inner = new OverflowException();
        var ex = new CalculationOverflowException("multiplication", inner);

        Assert.Equal("multiplication", ex.OperationName);
        Assert.Equal("The result of the multiplication is too large to represent.", ex.Message);
        Assert.Same(inner, ex.InnerException);
    }
}
