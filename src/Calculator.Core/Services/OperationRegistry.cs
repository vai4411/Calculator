using Calculator.Core.Abstractions;
using Calculator.Core.Exceptions;

namespace Calculator.Core.Services;

/// <summary>
/// Holds the available operations, keyed by symbol. Symbols match exactly
/// (no trimming or case-folding); cleaning up user input is the caller's job.
/// </summary>
public sealed class OperationRegistry : IOperationRegistry
{
    private readonly Dictionary<string, IOperation> _operations = new(StringComparer.Ordinal);
    private readonly List<string> _symbols = [];

    /// <exception cref="ArgumentNullException"><paramref name="operations"/> or one of its items is null.</exception>
    /// <exception cref="ArgumentException">A symbol is empty or used by more than one operation.</exception>
    public OperationRegistry(IEnumerable<IOperation> operations)
    {
        ArgumentNullException.ThrowIfNull(operations);

        foreach (var operation in operations)
        {
            ArgumentNullException.ThrowIfNull(operation, nameof(operations));

            if (string.IsNullOrWhiteSpace(operation.Symbol))
            {
                throw new ArgumentException(
                    $"Operation '{operation.GetType().Name}' has an empty symbol.", nameof(operations));
            }

            if (!_operations.TryAdd(operation.Symbol, operation))
            {
                throw new ArgumentException(
                    $"More than one operation uses the symbol '{operation.Symbol}'.", nameof(operations));
            }

            _symbols.Add(operation.Symbol);
        }
    }

    public IReadOnlyList<string> SupportedSymbols => _symbols;

    public bool IsSupported(string symbol)
    {
        ArgumentNullException.ThrowIfNull(symbol);
        return _operations.ContainsKey(symbol);
    }

    public IOperation Get(string symbol)
    {
        ArgumentNullException.ThrowIfNull(symbol);

        return _operations.TryGetValue(symbol, out var operation)
            ? operation
            : throw new UnsupportedOperationException(symbol);
    }
}
