using Calculator.Core.Exceptions;

namespace Calculator.Core.Operations;

public sealed class DivisionOperation : BinaryOperation
{
    public override string Symbol => "/";

    public override string Name => "division";

    protected override decimal Compute(decimal left, decimal right)
    {
        // Checked explicitly so the domain exception, not the runtime's, defines the behaviour.
        if (right == 0m)
        {
            throw new DivisionByZeroException();
        }

        return left / right;
    }
}
