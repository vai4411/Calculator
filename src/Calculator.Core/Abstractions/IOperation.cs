namespace Calculator.Core.Abstractions;

/// <summary>
/// A binary arithmetic operation, such as addition, identified by its symbol.
/// </summary>
public interface IOperation
{
    /// <summary>The symbol the user types to select this operation, e.g. "+".</summary>
    string Symbol { get; }

    /// <summary>A human-readable name used in messages, e.g. "addition".</summary>
    string Name { get; }

    /// <summary>Applies the operation to the two operands.</summary>
    /// <exception cref="Exceptions.CalculatorException">
    /// The operation cannot produce a valid result (for example, division by zero or overflow).
    /// </exception>
    decimal Execute(decimal left, decimal right);
}
