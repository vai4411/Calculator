using Calculator.ConsoleApp.Validation;

namespace Calculator.ConsoleApp.Abstractions;

/// <summary>
/// Turns raw text typed by the user into values the calculator can use.
/// </summary>
public interface IInputValidator
{
    /// <summary>The operators <see cref="ValidateOperator"/> accepts, e.g. "+", "-", "*", "/".</summary>
    IReadOnlyList<string> SupportedOperators { get; }

    /// <summary>Parses a number such as "12", "-3.5" or " 0.25 ".</summary>
    ValidationResult<decimal> ValidateNumber(string? input);

    /// <summary>Checks that the input is a supported operator and returns it without surrounding spaces.</summary>
    ValidationResult<string> ValidateOperator(string? input);
}
