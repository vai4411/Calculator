using Calculator.ConsoleApp.Tests.TestDoubles;
using Calculator.ConsoleApp.Validation;
using Calculator.Core.Abstractions;
using Calculator.Core.DependencyInjection;
using Calculator.Core.Operations;
using Calculator.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Calculator.ConsoleApp.Tests;

public class CalculatorAppTests
{
    /// <summary>Runs the app with the real calculator and validator, and returns everything it printed.</summary>
    private static FakeConsole Run(params string[] input)
    {
        var console = new FakeConsole(input);

        using var provider = new ServiceCollection().AddCalculatorCore().BuildServiceProvider();
        var app = new CalculatorApp(
            provider.GetRequiredService<ICalculator>(),
            new InputValidator(provider.GetRequiredService<IOperationRegistry>()),
            console);

        app.Run();
        return console;
    }

    // ---------- Calculations ----------

    [Theory]
    [InlineData("6", "+", "7", "Result: 6 + 7 = 13")]
    [InlineData("6", "-", "7", "Result: 6 - 7 = -1")]
    [InlineData("6", "*", "7", "Result: 6 * 7 = 42")]
    [InlineData("42", "/", "7", "Result: 42 / 7 = 6")]
    [InlineData("10", "/", "4", "Result: 10 / 4 = 2.5")]
    [InlineData("-2.5", "*", "-2", "Result: -2.5 * -2 = 5")]
    [InlineData("5", "-", "-3", "Result: 5 - -3 = 8")]
    public void Run_ValidCalculation_PrintsResult(string left, string op, string right, string expected)
    {
        var console = Run(left, op, right, "q");

        Assert.Contains(expected, console.OutputLines);
    }

    [Fact]
    public void Run_FormatsNumbersWithoutTrailingZeros()
    {
        var console = Run("1.50", "+", "1.50", "q");

        Assert.Contains("Result: 1.5 + 1.5 = 3", console.OutputLines);
    }

    [Fact]
    public void Run_ZeroTimesNegative_PrintsZeroWithoutSign()
    {
        var console = Run("0", "*", "-5", "q");

        Assert.Contains("Result: 0 * -5 = 0", console.OutputLines);
    }

    [Fact]
    public void Run_RepeatingDecimal_PrintsFullPrecision()
    {
        var console = Run("1", "/", "3", "q");

        Assert.Contains("Result: 1 / 3 = 0.3333333333333333333333333333", console.OutputLines);
    }

    [Fact]
    public void Run_SeveralCalculations_PrintsEachResult()
    {
        var console = Run("1", "+", "1", "2", "*", "3", "q");

        Assert.Contains("Result: 1 + 1 = 2", console.OutputLines);
        Assert.Contains("Result: 2 * 3 = 6", console.OutputLines);
    }

    // ---------- Calculation errors ----------

    [Fact]
    public void Run_DivisionByZero_PrintsErrorAndKeepsRunning()
    {
        var console = Run("10", "/", "0", "4", "+", "4", "q");

        Assert.Contains("Error: Cannot divide by zero.", console.OutputLines);
        Assert.Contains("Result: 4 + 4 = 8", console.OutputLines);
        Assert.EndsWith("Goodbye!", console.OutputLines.Last());
    }

    [Fact]
    public void Run_Overflow_PrintsErrorAndKeepsRunning()
    {
        var console = Run("79228162514264337593543950335", "*", "2", "1", "+", "1", "q");

        Assert.Contains("Error: The result of the multiplication is too large to represent.", console.OutputLines);
        Assert.Contains("Result: 1 + 1 = 2", console.OutputLines);
    }

    // ---------- Invalid input ----------

    [Fact]
    public void Run_InvalidFirstNumber_ShowsErrorAndAsksAgain()
    {
        var console = Run("abc", "5", "+", "3", "q");

        Assert.Contains("Invalid input: 'abc' is not a valid number.", console.OutputLines);
        Assert.Contains("Result: 5 + 3 = 8", console.OutputLines);
    }

    [Fact]
    public void Run_InvalidOperator_ShowsErrorAndAsksAgain()
    {
        var console = Run("5", "%", "", "*", "3", "q");

        Assert.Contains("Invalid input: '%' is not a supported operator. Use one of: +, -, *, /.", console.OutputLines);
        Assert.Contains("Invalid input: Please enter an operator (+, -, *, /).", console.OutputLines);
        Assert.Contains("Result: 5 * 3 = 15", console.OutputLines);
    }

    [Fact]
    public void Run_InvalidSecondNumber_AsksOnlyForSecondNumberAgain()
    {
        var console = Run("5", "+", "1,5", "1.5", "q");

        Assert.Contains("'1,5' is not a valid number", console.Output);
        Assert.Contains("Result: 5 + 1.5 = 6.5", console.OutputLines);
        // Asked once in this round, and once more in the next round (answered with "q").
        Assert.Equal(2, CountOccurrences(console.Output, "First number: "));
        // Asked twice in this round: once rejected, once accepted.
        Assert.Equal(2, CountOccurrences(console.Output, "Second number: "));
    }

    // ---------- Quitting ----------

    [Theory]
    [InlineData("q")]
    [InlineData("Q")]
    [InlineData("quit")]
    [InlineData("QUIT")]
    [InlineData("  q  ")]
    public void Run_QuitCommand_EndsSession(string quit)
    {
        var console = Run(quit, "1", "+", "1");

        Assert.DoesNotContain("Result:", console.Output);
        Assert.Equal("Goodbye!", console.OutputLines.Last());
    }

    [Theory]
    [InlineData("5", "q")]
    [InlineData("5", "+", "q")]
    public void Run_QuitAtLaterPrompt_EndsWithoutCalculating(params string[] input)
    {
        var console = Run(input);

        Assert.DoesNotContain("Result:", console.Output);
        Assert.Equal("Goodbye!", console.OutputLines.Last());
    }

    [Fact]
    public void Run_EndOfInput_EndsSessionGracefully()
    {
        var console = Run("5", "+");

        Assert.Equal("Goodbye!", console.OutputLines.Last());
    }

    [Fact]
    public void Run_ShowsWelcomeAndHowToQuit()
    {
        var lines = Run("q").OutputLines.ToList();

        Assert.Equal("Simple Calculator", lines[0]);
        Assert.Equal("Type 'q' at any prompt to quit.", lines[1]);
    }

    [Fact]
    public void Run_OperatorPrompt_ListsTheRegisteredOperations()
    {
        var registry = new OperationRegistry([new AdditionOperation(), new SubtractionOperation()]);
        var console = new FakeConsole("1", "q");
        var app = new CalculatorApp(new CalculatorService(registry), new InputValidator(registry), console);

        app.Run();

        Assert.Contains("Operator (+, -): q", console.OutputLines);
    }

    // ---------- Construction ----------

    [Fact]
    public void Constructor_NullDependencies_ThrowArgumentNullException()
    {
        using var provider = new ServiceCollection().AddCalculatorCore().BuildServiceProvider();
        var calculator = provider.GetRequiredService<ICalculator>();
        var validator = new InputValidator(provider.GetRequiredService<IOperationRegistry>());
        var console = new FakeConsole();

        Assert.Throws<ArgumentNullException>(() => new CalculatorApp(null!, validator, console));
        Assert.Throws<ArgumentNullException>(() => new CalculatorApp(calculator, null!, console));
        Assert.Throws<ArgumentNullException>(() => new CalculatorApp(calculator, validator, null!));
    }

    private static int CountOccurrences(string text, string value) =>
        (text.Length - text.Replace(value, string.Empty).Length) / value.Length;
}
