namespace Calculator.Core.Operations;

public sealed class AdditionOperation : BinaryOperation
{
    public override string Symbol => "+";

    public override string Name => "addition";

    protected override decimal Compute(decimal left, decimal right) => left + right;
}
