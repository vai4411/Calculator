using Calculator.Core.Abstractions;

namespace Calculator.Core.Services;

/// <summary>
/// Finds the requested operation and runs it.
/// </summary>
public sealed class CalculatorService : ICalculator
{
    private readonly IOperationRegistry _registry;

    public CalculatorService(IOperationRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _registry = registry;
    }

    public decimal Calculate(decimal left, string operatorSymbol, decimal right)
    {
        var operation = _registry.Get(operatorSymbol);
        return operation.Execute(left, right);
    }
}
