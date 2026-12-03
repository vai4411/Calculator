using System.Text;
using Calculator.ConsoleApp.Abstractions;

namespace Calculator.ConsoleApp.Tests.TestDoubles;

/// <summary>
/// Supplies scripted input lines and records all output. Once the script runs out,
/// ReadLine returns null (end of input), so a test can never hang waiting for input.
/// </summary>
internal sealed class FakeConsole(params string[] inputLines) : IConsole
{
    private readonly Queue<string> _input = new(inputLines);
    private readonly StringBuilder _output = new();

    public string Output => _output.ToString();

    public IEnumerable<string> OutputLines =>
        Output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    public void Write(string text) => _output.Append(text);

    public void WriteLine(string text = "") => _output.AppendLine(text);

    /// <summary>
    /// Returns the next scripted line and echoes it, as a terminal shows what the user typed,
    /// so <see cref="Output"/> reads like a real session.
    /// </summary>
    public string? ReadLine()
    {
        if (!_input.TryDequeue(out var line))
        {
            _output.AppendLine();
            return null;
        }

        _output.AppendLine(line);
        return line;
    }
}
