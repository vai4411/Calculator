using Calculator.Core.Abstractions;
using Calculator.Core.Exceptions;
using Calculator.Core.Services;
using Calculator.Core.Tests.TestDoubles;

namespace Calculator.Core.Tests.Services;

public class OperationRegistryTests
{
    private readonly FakeOperation _plus = new("+");
    private readonly FakeOperation _minus = new("-");

    private OperationRegistry CreateRegistry() => new([_plus, _minus]);

    [Fact]
    public void Get_KnownSymbol_ReturnsMatchingOperation()
    {
        var registry = CreateRegistry();

        Assert.Same(_plus, registry.Get("+"));
        Assert.Same(_minus, registry.Get("-"));
    }

    [Theory]
    [InlineData("%")]
    [InlineData("")]
    [InlineData(" + ")]
    [InlineData("plus")]
    public void Get_UnknownSymbol_ThrowsUnsupportedOperationException(string symbol)
    {
        var registry = CreateRegistry();

        var ex = Assert.Throws<UnsupportedOperationException>(() => registry.Get(symbol));

        Assert.Equal(symbol, ex.Symbol);
    }

    [Fact]
    public void Get_NullSymbol_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => CreateRegistry().Get(null!));
    }

    [Theory]
    [InlineData("+", true)]
    [InlineData("-", true)]
    [InlineData("*", false)]
    [InlineData("", false)]
    public void IsSupported_ReportsWhetherSymbolIsRegistered(string symbol, bool expected)
    {
        Assert.Equal(expected, CreateRegistry().IsSupported(symbol));
    }

    [Fact]
    public void SupportedSymbols_ListsSymbolsInRegistrationOrder()
    {
        Assert.Equal(["+", "-"], CreateRegistry().SupportedSymbols);
    }

    [Fact]
    public void Constructor_WithNoOperations_CreatesEmptyRegistry()
    {
        var registry = new OperationRegistry([]);

        Assert.Empty(registry.SupportedSymbols);
        Assert.False(registry.IsSupported("+"));
    }

    [Fact]
    public void Constructor_DuplicateSymbol_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(
            () => new OperationRegistry([new FakeOperation("+"), new FakeOperation("+")]));

        Assert.Contains("'+'", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptySymbol_ThrowsArgumentException(string symbol)
    {
        Assert.Throws<ArgumentException>(() => new OperationRegistry([new FakeOperation(symbol)]));
    }

    [Fact]
    public void Constructor_NullCollection_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new OperationRegistry(null!));
    }

    [Fact]
    public void Constructor_NullOperation_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new OperationRegistry([_plus, null!]));
    }

    [Fact]
    public void Registry_DoesNotChange_WhenSourceListChangesLater()
    {
        var source = new List<IOperation> { _plus };
        var registry = new OperationRegistry(source);

        source.Add(_minus);

        Assert.False(registry.IsSupported("-"));
    }
}
