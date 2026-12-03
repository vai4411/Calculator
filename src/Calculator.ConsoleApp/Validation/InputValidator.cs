using System.Globalization;
using Calculator.ConsoleApp.Abstractions;
using Calculator.Core.Abstractions;

namespace Calculator.ConsoleApp.Validation;

/// <summary>
/// Validates numbers and operators typed by the user.
/// Numbers always use '.' as the decimal separator, whatever the machine's regional settings.
/// </summary>
public sealed class InputValidator : IInputValidator
{
    // Plain numbers only: optional sign, digits, optional decimal point.
    // No thousands separators, exponents, currency symbols or parentheses.
    private const NumberStyles AllowedNumberStyle =
        NumberStyles.AllowLeadingWhite |
        NumberStyles.AllowTrailingWhite |
        NumberStyles.AllowLeadingSign |
        NumberStyles.AllowDecimalPoint;

    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    private readonly IOperationRegistry _registry;

    public InputValidator(IOperationRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _registry = registry;
    }

    public IReadOnlyList<string> SupportedOperators => _registry.SupportedSymbols;

    public ValidationResult<decimal> ValidateNumber(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return ValidationResult<decimal>.Failure("Please enter a number.");
        }

        var text = input.Trim();

        if (decimal.TryParse(text, AllowedNumberStyle, Culture, out var number))
        {
            return ValidationResult<decimal>.Success(number);
        }

        // decimal.TryParse fails both for bad text and for numbers that are too big.
        // double has a far larger range, so if it accepts the text, the format was fine
        // and the number is simply out of range. (IsFinite excludes "NaN" and "Infinity",
        // which double accepts as words.)
        if (double.TryParse(text, AllowedNumberStyle, Culture, out var asDouble) && double.IsFinite(asDouble))
        {
            return ValidationResult<decimal>.Failure(
                $"'{text}' is too large. Numbers must be between {decimal.MinValue} and {decimal.MaxValue}.");
        }

        if (text.Contains(','))
        {
            return ValidationResult<decimal>.Failure(
                $"'{text}' is not a valid number. Use '.' as the decimal separator (for example 1.5) " +
                "and don't use thousands separators.");
        }

        return ValidationResult<decimal>.Failure($"'{text}' is not a valid number.");
    }

    public ValidationResult<string> ValidateOperator(string? input)
    {
        var supported = string.Join(", ", SupportedOperators);

        if (string.IsNullOrWhiteSpace(input))
        {
            return ValidationResult<string>.Failure($"Please enter an operator ({supported}).");
        }

        var symbol = input.Trim();

        return _registry.IsSupported(symbol)
            ? ValidationResult<string>.Success(symbol)
            : ValidationResult<string>.Failure($"'{symbol}' is not a supported operator. Use one of: {supported}.");
    }
}
