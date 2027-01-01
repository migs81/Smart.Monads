

# 📚 Smart.Monads

## 📝 Description

Smart.Monads is a lightweight .NET library providing common functional programming types for handling optional values, alternative outcomes, and operations that may succeed or fail.

It helps write cleaner, more predictable code by making value handling and error propagation explicit.

## ✨ Features

### Monads

- **Option** – Represents an optional value that may or may not be present.
- **Either** – Represents one of two possible alternatives.
- **Result** – Represents the success or failure of an operation.

### Operations

- **Map** – Transforms the contained value while preserving its context.
- **Bind** – Chains operations that return the same monadic type.
- **Match** – Handles both possible states and returns a value.
- **On** – Executes an action depending on the current state.

## 🛠️ Prerequisites

- .NET SDK compatible with the target frameworks.
- An IDE such as Visual Studio, JetBrains Rider, or Visual Studio Code (optional).

## 📦 Installation

Clone the repository and build the solution:

```bash
git clone https://github.com/migs81/Smart.Monads.git
cd Smart.Monads
dotnet build
```

## 🚀 Usage

### Option

Use `Option<T>` when a value may or may not exist.

```csharp
Option<string> name = Option<string>.Some("John");

var length = name.Map(value => value.Length);
```

### Either

Use `Either<TLeft, TRight>` when a value can represent one of two possible alternatives.

```csharp
Either<string, int> result = 42;

var message = result.Match(
    left => $"Text: {left}",
    right => $"Number: {right}");
```

### Result

Use `Result<T>` when an operation can either succeed or fail.

```csharp
Result<int> result = 42;

var doubled = result.Map(value => value * 2);

var message = result.Match(
    success => $"Success: {success}",
    failure => $"Error: {failure.Message}");
```

You can also propagate failures through chained operations using `Bind()`:

```csharp
Result<int> result = 42;

var finalResult = result
    .Bind(value => (Result<int>)(value * 2))
    .Bind(value => (Result<int>)(value + 10));
```

## 📊 Benchmarks

Performance benchmarks are available in the `benchmarks/` folder.

Run them using BenchmarkDotNet:

```bash
cd benchmarks/Smart.Monads
dotnet run -c Release
```

## 📂 Project Structure

```text
Smart.Monads/
├── src/
│   └── Smart.Monads/                  # Core library
├── benchmarks/
│   └── Smart.Monads.Benchmarks/       # Performance benchmarks
├── tests/
│   └── Smart.Monads.Tests/            # Unit tests
└── README.md                          # This file
```

## 📄 License

This project is licensed under the [MIT License](LICENSE).