namespace Calculator.Core.Abstractions;

/// <summary>
/// Looks up the available operations by their symbol.
/// </summary>
public interface IOperationRegistry
{
    /// <summary>All supported symbols, in registration order (e.g. "+", "-", "*", "/").</summary>
    IReadOnlyList<string> SupportedSymbols { get; }

    /// <summary>Returns true if an operation is registered for <paramref name="symbol"/>.</summary>
    bool IsSupported(string symbol);

    /// <summary>Returns the operation registered for <paramref name="symbol"/>.</summary>
    /// <exception cref="Exceptions.UnsupportedOperationException">No operation uses this symbol.</exception>
    IOperation Get(string symbol);
}
