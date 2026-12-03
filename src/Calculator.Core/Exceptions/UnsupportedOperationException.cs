namespace Calculator.Core.Exceptions;

/// <summary>Thrown when no operation is registered for the requested symbol.</summary>
public sealed class UnsupportedOperationException : CalculatorException
{
    public UnsupportedOperationException(string symbol)
        : base($"The operation '{symbol}' is not supported.")
    {
        Symbol = symbol;
    }

    /// <summary>The symbol that was requested.</summary>
    public string Symbol { get; }
}
