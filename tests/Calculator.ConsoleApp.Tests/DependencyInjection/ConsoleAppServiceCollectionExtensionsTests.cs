using Calculator.ConsoleApp.Abstractions;
using Calculator.ConsoleApp.DependencyInjection;
using Calculator.ConsoleApp.IO;
using Calculator.ConsoleApp.Tests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace Calculator.ConsoleApp.Tests.DependencyInjection;

public class ConsoleAppServiceCollectionExtensionsTests
{
    [Fact]
    public void AddCalculatorConsoleApp_ResolvesAllServices_WithValidation()
    {
        using var provider = new ServiceCollection()
            .AddCalculatorConsoleApp()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        Assert.NotNull(provider.GetRequiredService<CalculatorApp>());
        Assert.IsType<SystemConsole>(provider.GetRequiredService<IConsole>());
    }

    [Fact]
    public void AddCalculatorConsoleApp_KeepsAConsoleRegisteredEarlier()
    {
        var fake = new FakeConsole("2", "*", "21", "q");
        using var provider = new ServiceCollection()
            .AddSingleton<IConsole>(fake)
            .AddCalculatorConsoleApp()
            .BuildServiceProvider();

        provider.GetRequiredService<CalculatorApp>().Run();

        Assert.Contains("Result: 2 * 21 = 42", fake.OutputLines);
    }
}
