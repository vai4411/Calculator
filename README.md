# Simple Calculator

A console calculator written in C# on .NET 9. It supports addition, subtraction,
multiplication and division, validates everything the user types, and reports
errors such as division by zero clearly instead of crashing.

```
Simple Calculator
Type 'q' at any prompt to quit.

First number: 12
Operator (+, -, *, /): /
Second number: 0
Error: Cannot divide by zero.

First number: abc
Invalid input: 'abc' is not a valid number.
First number: 7.5
Operator (+, -, *, /): *
Second number: 2
Result: 7.5 * 2 = 15

First number: q
Goodbye!
```

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## Getting started

Run these from the repository root.

```powershell
dotnet build                                      # build everything
dotnet run --project src/Calculator.ConsoleApp    # start the calculator
dotnet test                                       # run all unit tests
```

Useful test options:

```powershell
dotnet test --logger "console;verbosity=detailed"     # list every test
dotnet test --filter "FullyQualifiedName~Division"    # run only matching tests
dotnet test --collect:"XPlat Code Coverage"           # write a coverage report under tests/*/TestResults
```

## Using the calculator

- Enter a number, an operator (`+`, `-`, `*`, `/`), then a second number.
- Numbers may be negative or have decimals: `-3`, `2.5`, `.5`.
  Always use `.` as the decimal point, whatever your regional settings;
  thousands separators (`1,000`) and exponents (`1e5`) are not accepted.
- Invalid input is explained and only that question is asked again.
- Type `q` or `quit` at any prompt to exit. End of input (Ctrl+Z then Enter on Windows,
  Ctrl+D on Linux/macOS) also exits.

Numbers use `decimal`, so results are exact for decimal values (`0.1 + 0.2 = 0.3`),
with up to 28 decimal places. The supported range is about ±7.9 × 10²⁸; larger results
are reported as an error.

## Project structure

```
calculator/
├── Calculator.sln
├── Directory.Build.props            Shared build settings (net9.0, nullable, warnings as errors)
├── src/
│   ├── Calculator.Core/             Calculation logic. No console or text parsing.
│   │   ├── Abstractions/            ICalculator, IOperation, IOperationRegistry
│   │   ├── Operations/              BinaryOperation base + Addition/Subtraction/Multiplication/Division
│   │   ├── Exceptions/              CalculatorException and its subclasses
│   │   ├── Services/                CalculatorService, OperationRegistry
│   │   └── DependencyInjection/     AddCalculatorCore()
│   └── Calculator.ConsoleApp/       User interface.
│       ├── Abstractions/            IConsole, IInputValidator
│       ├── Validation/              InputValidator, ValidationResult<T>
│       ├── IO/                      SystemConsole
│       ├── DependencyInjection/     AddCalculatorConsoleApp()
│       ├── CalculatorApp.cs         The interactive loop
│       └── Program.cs               Composition root: wires services and starts the app
└── tests/
    ├── Calculator.Core.Tests/       Operations, exceptions, registry, service, DI wiring
    └── Calculator.ConsoleApp.Tests/ Validation, the interactive loop (via a fake console), DI wiring
```

## Design

```
Calculator.ConsoleApp  ──►  Calculator.Core
```

`Calculator.Core` has no dependency on the console app, so the same logic could be
reused behind a different front end (desktop, web API) unchanged.

**How a calculation flows**

1. `CalculatorApp` reads text through `IConsole`.
2. `InputValidator` turns the text into a `decimal` or an operator symbol, or returns an
   error message, which the app shows before asking again.
3. `CalculatorService` asks `OperationRegistry` for the operation matching the symbol and runs it.
4. The operation returns the result, or throws a `CalculatorException`
   (`DivisionByZeroException`, `CalculationOverflowException`, `UnsupportedOperationException`),
   which the app catches and shows as `Error: ...`.

**SOLID in practice**

| Principle | Where |
|---|---|
| Single responsibility | Parsing, calculating, operation lookup, console I/O and the app loop are separate classes. |
| Open/closed | New operations are new classes; the registry, service and UI don't change. |
| Liskov substitution | Any `IOperation` works wherever another does; `BinaryOperation` gives all of them the same overflow behaviour. |
| Interface segregation | Small, single-purpose interfaces (`IOperation`, `IOperationRegistry`, `ICalculator`, `IInputValidator`, `IConsole`). |
| Dependency inversion | Classes depend on interfaces; concrete types are chosen only in the DI registration (`Program.cs`). |

**Error handling**

- *Invalid input* (user mistakes) is not exceptional: the validator returns a `ValidationResult`.
- *Calculation errors* are `CalculatorException`s, caught in one place in `CalculatorApp`.
- *Programming errors* (null arguments, duplicate operation symbols) throw standard
  `ArgumentException`s, and anything unexpected is caught in `Program.cs`, which exits with code 1.

## Adding an operation

For example, modulo (`%`):

1. Add `src/Calculator.Core/Operations/ModuloOperation.cs`:

   ```csharp
   public sealed class ModuloOperation : BinaryOperation
   {
       public override string Symbol => "%";
       public override string Name => "modulo";

       protected override decimal Compute(decimal left, decimal right) =>
           right == 0m ? throw new DivisionByZeroException() : left % right;
   }
   ```

2. Register it in `ServiceCollectionExtensions.AddCalculatorCore()`:

   ```csharp
   ServiceDescriptor.Singleton<IOperation, ModuloOperation>(),
   ```

3. Add tests in `tests/Calculator.Core.Tests/Operations/`.

Nothing else changes: the operator prompt and the validator's error messages are built
from the registered operations, so `%` appears in them automatically.
