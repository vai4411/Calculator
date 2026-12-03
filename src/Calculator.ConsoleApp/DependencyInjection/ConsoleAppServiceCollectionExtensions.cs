using Calculator.ConsoleApp.Abstractions;
using Calculator.ConsoleApp.IO;
using Calculator.ConsoleApp.Validation;
using Calculator.Core.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Calculator.ConsoleApp.DependencyInjection;

public static class ConsoleAppServiceCollectionExtensions
{
    /// <summary>Registers the calculator core plus everything the console app needs.</summary>
    public static IServiceCollection AddCalculatorConsoleApp(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddCalculatorCore();
        services.TryAddSingleton<IInputValidator, InputValidator>();
        services.TryAddSingleton<IConsole, SystemConsole>();
        services.TryAddSingleton<CalculatorApp>();

        return services;
    }
}
