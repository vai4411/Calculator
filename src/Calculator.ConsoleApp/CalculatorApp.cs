using System.Globalization;
using Calculator.ConsoleApp.Abstractions;
using Calculator.ConsoleApp.Validation;
using Calculator.Core.Abstractions;
using Calculator.Core.Exceptions;

namespace Calculator.ConsoleApp;

/// <summary>
/// The interactive loop: ask for two numbers and an operator, show the result, repeat.
/// Invalid input is re-asked; calculation errors are reported and the loop continues.
/// Typing "q" or "quit" at any prompt, or reaching end of input, ends the session.
/// </summary>
public sealed class CalculatorApp
{
    // Up to 28 decimal places (decimal's maximum), with trailing zeros removed: 3.00 -> "3".
    private const string NumberFormat = "0.############################";

    private readonly ICalculator _calculator;
    private readonly IInputValidator _validator;
    private readonly IConsole _console;
    private readonly string _operatorPrompt;

    public CalculatorApp(ICalculator calculator, IInputValidator validator, IConsole console)
    {
        ArgumentNullException.ThrowIfNull(calculator);
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(console);

        _calculator = calculator;
        _validator = validator;
        _console = console;
        _operatorPrompt = $"Operator ({string.Join(", ", validator.SupportedOperators)}): ";
    }

    public void Run()
    {
        _console.WriteLine("Simple Calculator");
        _console.WriteLine("Type 'q' at any prompt to quit.");

        while (TryRunOneCalculation())
        {
        }

        _console.WriteLine("Goodbye!");
    }

    /// <returns>False if the user chose to quit.</returns>
    private bool TryRunOneCalculation()
    {
        _console.WriteLine();

        if (!TryPrompt("First number: ", _validator.ValidateNumber, out var left) ||
            !TryPrompt(_operatorPrompt,_validator.ValidateOperator, out var symbol) ||
            !TryPrompt("Second number: ", _validator.ValidateNumber, out var right))
        {
            return false;
        }

        try
        {
            var result = _calculator.Calculate(left, symbol, right);
            _console.WriteLine($"Result: {Format(left)} {symbol} {Format(right)} = {Format(result)}");
        }
        catch (CalculatorException ex)
        {
            _console.WriteLine($"Error: {ex.Message}");
        }

        return true;
    }

    /// <summary>
    /// Asks until the input is valid. Returns false if the user quits or input ends.
    /// </summary>
    private bool TryPrompt<T>(string prompt, Func<string?, ValidationResult<T>> validate, out T value)
    {
        while (true)
        {
            _console.Write(prompt);
            var input = _console.ReadLine();

            if (IsQuitCommand(input))
            {
                value = default!;
                return false;
            }

            var result = validate(input);
            if (result.IsValid)
            {
                value = result.Value;
                return true;
            }

            _console.WriteLine($"Invalid input: {result.ErrorMessage}");
        }
    }

    private static bool IsQuitCommand(string? input)
    {
        if (input is null)
        {
            return true; // End of input (e.g. Ctrl+Z, or piped input finished).
        }

        var text = input.Trim();
        return text.Equals("q", StringComparison.OrdinalIgnoreCase)
            || text.Equals("quit", StringComparison.OrdinalIgnoreCase);
    }

    private static string Format(decimal value) => value.ToString(NumberFormat, CultureInfo.InvariantCulture);
}
