namespace Calculator.Core.Exceptions;

/// <summary>Thrown when the divisor of a division is zero.</summary>
public sealed class DivisionByZeroException : CalculatorException
{
    public DivisionByZeroException()
        : base("Cannot divide by zero.")
    {
    }
}
