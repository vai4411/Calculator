using Calculator.Core.Abstractions;

namespace Calculator.Core.Tests.TestDoubles;

/// <summary>
/// An operation that returns a fixed result and records the operands it received.
/// </summary>
internal sealed class FakeOperation(string symbol, decimal result = 0m) : IOperation
{
    public string Symbol { get; } = symbol;

    public string Name => $"fake '{Symbol}'";

    public (decimal Left, decimal Right)? LastCall { get; private set; }

    public decimal Execute(decimal left, decimal right)
    {
        LastCall = (left, right);
        return result;
    }
}
