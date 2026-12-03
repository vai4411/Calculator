using Calculator.ConsoleApp.Abstractions;

namespace Calculator.ConsoleApp.IO;

/// <summary>An <see cref="IConsole"/> backed by <see cref="Console"/>.</summary>
public sealed class SystemConsole : IConsole
{
    public void Write(string text) => Console.Write(text);

    public void WriteLine(string text = "") => Console.WriteLine(text);

    public string? ReadLine() => Console.ReadLine();
}
