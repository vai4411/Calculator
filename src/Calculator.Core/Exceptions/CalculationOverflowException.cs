namespace Calculator.Core.Exceptions;

/// <summary>Thrown when a result is outside the range a <see cref="decimal"/> can hold.</summary>
public sealed class CalculationOverflowException : CalculatorException
{
    public CalculationOverflowException(string operationName, Exception innerException)
        : base($"The result of the {operationName} is too large to represent.", innerException)
    {
        OperationName = operationName;
    }

    /// <summary>The name of the operation that overflowed, e.g. "multiplication".</summary>
    public string OperationName { get; }
}
