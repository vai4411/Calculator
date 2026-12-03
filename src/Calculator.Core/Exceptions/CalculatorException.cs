namespace Calculator.Core.Exceptions;

/// <summary>
/// Base type for all expected calculator errors. Callers can catch this one type
/// to report any calculation problem to the user.
/// </summary>
public abstract class CalculatorException : Exception
{
    protected CalculatorException(string message)
        : base(message)
    {
    }

    protected CalculatorException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
