using Calculator.Core.Abstractions;
using Calculator.Core.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace Calculator.Core.Tests.DependencyInjection;

public class ServiceCollectionExtensionsTests
{
    private static ServiceProvider BuildProvider(Action<IServiceCollection> configure)
    {
        var services = new ServiceCollection();
        configure(services);
        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });
    }

    [Fact]
    public void AddCalculatorCore_RegistersAWorkingCalculator()
    {
        using var provider = BuildProvider(s => s.AddCalculatorCore());

        var calculator = provider.GetRequiredService<ICalculator>();

        Assert.Equal(5m, calculator.Calculate(2m, "+", 3m));
        Assert.Equal(-1m, calculator.Calculate(2m, "-", 3m));
        Assert.Equal(6m, calculator.Calculate(2m, "*", 3m));
        Assert.Equal(2.5m, calculator.Calculate(5m, "/", 2m));
    }

    [Fact]
    public void AddCalculatorCore_RegistersTheFourStandardOperations()
    {
        using var provider = BuildProvider(s => s.AddCalculatorCore());

        var registry = provider.GetRequiredService<IOperationRegistry>();

        Assert.Equal(["+", "-", "*", "/"], registry.SupportedSymbols);
    }

    [Fact]
    public void AddCalculatorCore_CalledTwice_DoesNotRegisterOperationsTwice()
    {
        using var provider = BuildProvider(s => s.AddCalculatorCore().AddCalculatorCore());

        Assert.Equal(4, provider.GetServices<IOperation>().Count());
        Assert.NotNull(provider.GetRequiredService<ICalculator>());
    }

    [Fact]
    public void AddCalculatorCore_NullServices_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => ServiceCollectionExtensions.AddCalculatorCore(null!));
    }
}
