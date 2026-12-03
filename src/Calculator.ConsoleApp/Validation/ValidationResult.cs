namespace Calculator.ConsoleApp.Validation;

/// <summary>
/// The outcome of validating user input: either a parsed value or an error message
/// that can be shown to the user as-is.
/// </summary>
public sealed class ValidationResult<T>
{
    private readonly T? _value;

    private ValidationResult(bool isValid, T? value, string? errorMessage)
    {
        IsValid = isValid;
        _value = value;
        ErrorMessage = errorMessage;
    }

    public bool IsValid { get; }

    /// <summary>The error to show the user; null when the input is valid.</summary>
    public string? ErrorMessage { get; }

    /// <summary>The parsed value.</summary>
    /// <exception cref="InvalidOperationException">The input was not valid.</exception>
    public T Value => IsValid
        ? _value!
        : throw new InvalidOperationException("An invalid result has no value. Check IsValid first.");

    public static ValidationResult<T> Success(T value) => new(true, value, null);

    public static ValidationResult<T> Failure(string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        return new(false, default, errorMessage);
    }
}
