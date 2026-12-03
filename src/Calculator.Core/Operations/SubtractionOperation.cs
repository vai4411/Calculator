namespace Calculator.Core.Operations;

public sealed class SubtractionOperation : BinaryOperation
{
    public override string Symbol => "-";

    public override string Name => "subtraction";

    protected override decimal Compute(decimal left, decimal right) => left - right;
}
