using Calculator.Core.Abstractions;
using Calculator.Core.Operations;
using Calculator.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Calculator.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the calculator, its registry and the four standard operations.
    /// To add an operation, register another <see cref="IOperation"/>; nothing else changes.
    /// Safe to call more than once.
    /// </summary>
    public static IServiceCollection AddCalculatorCore(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddEnumerable(
        [
            ServiceDescriptor.Singleton<IOperation, AdditionOperation>(),
            ServiceDescriptor.Singleton<IOperation, SubtractionOperation>(),
            ServiceDescriptor.Singleton<IOperation, MultiplicationOperation>(),
            ServiceDescriptor.Singleton<IOperation, DivisionOperation>(),
        ]);

        services.TryAddSingleton<IOperationRegistry, OperationRegistry>();
        services.TryAddSingleton<ICalculator, CalculatorService>();

        return services;
    }
}
