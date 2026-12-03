using Calculator.ConsoleApp;
using Calculator.ConsoleApp.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

using var provider = new ServiceCollection()
    .AddCalculatorConsoleApp()
    .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

try
{
    provider.GetRequiredService<CalculatorApp>().Run();
    return 0;
}
catch (Exception ex)
{
    // Expected errors are handled inside the app; anything reaching here is a bug.
    Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
    return 1;
}
