namespace Calculator.Core.Operations;

public sealed class MultiplicationOperation : BinaryOperation
{
    public override string Symbol => "*";

    public override string Name => "multiplication";

    protected override decimal Compute(decimal left, decimal right) => left * right;
}
