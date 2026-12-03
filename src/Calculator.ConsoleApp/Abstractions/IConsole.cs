namespace Calculator.ConsoleApp.Abstractions;

/// <summary>
/// The text input and output the app needs. Lets tests supply input and capture output
/// without a real console.
/// </summary>
public interface IConsole
{
    void Write(string text);

    void WriteLine(string text = "");

    /// <summary>Reads one line, or returns null when there is no more input (end of stream).</summary>
    string? ReadLine();
}
