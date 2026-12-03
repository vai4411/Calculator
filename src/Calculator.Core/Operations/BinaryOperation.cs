using Calculator.Core.Abstractions;
using Calculator.Core.Exceptions;

namespace Calculator.Core.Operations;

/// <summary>
/// Base class for operations. Translates the runtime's <see cref="OverflowException"/>
/// into a <see cref="CalculationOverflowException"/> so every operation reports
/// overflow the same way.
/// </summary>
public abstract class BinaryOperation : IOperation
{
    public abstract string Symbol { get; }

    public abstract string Name { get; }

    public decimal Execute(decimal left, decimal right)
    {
        try
        {
            return Compute(left, right);
        }
        catch (OverflowException ex)
        {
            throw new CalculationOverflowException(Name, ex);
        }
    }

    /// <summary>Performs the actual arithmetic.</summary>
    protected abstract decimal Compute(decimal left, decimal right);
}
