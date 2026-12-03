namespace Calculator.Core.Abstractions;

/// <summary>
/// Performs a calculation such as <c>12 / 4</c>.
/// </summary>
public interface ICalculator
{
    /// <summary>Applies the operation identified by <paramref name="operatorSymbol"/> to the operands.</summary>
    /// <exception cref="Exceptions.CalculatorException">
    /// The operator is not supported, or the calculation has no valid result
    /// (division by zero, overflow).
    /// </exception>
    decimal Calculate(decimal left, string operatorSymbol, decimal right);
}
