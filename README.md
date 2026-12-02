# Akvelon Task: FizzBuzz

A small .NET 8 console application that rewrites text using the FizzBuzz rules. Every third
word becomes `Fizz`, every fifth word becomes `Buzz`, and words at positions divisible by
both become `FizzBuzz`.

The project also exposes the detector as a reusable class and includes an xUnit test suite.

## Features

- Replaces words at the correct 1-based positions.
- Preserves the original whitespace, including tabs and line breaks.
- Keeps punctuation around replaced words, so `"lamb",` becomes `"Buzz",`.
- Skips tokens that contain no letters or digits without shifting word positions.
- Returns both the rewritten text and the number of replacements.
- Rejects null and out-of-range input with clear exceptions.
- Uses no regex, `string.Split`, LINQ, or third-party FizzBuzz logic in the detector.

## Rules

- Words are separated by whitespace.
- A token counts as a word when it contains at least one letter or digit.
- Every 3rd word becomes `Fizz`.
- Every 5th word becomes `Buzz`.
- Words at positions divisible by both become `FizzBuzz`.
- A `FizzBuzz` replacement counts as one replacement, not two.
- The input must be non-null and between 7 and 100 characters long.

## Requirements

- .NET 8 SDK or newer.
- A .NET SDK or IDE that supports the `.slnx` solution format if you want to open the
  solution file directly.

The projects target `net8.0`.

## Project Structure

```text
Akvelon Task.slnx
Akvelon Task/
  FizzBuzz/
    IFizzBuzzDetector.cs
    FizzBuzzDetector.cs
    FizzBuzzResult.cs
  Program.cs
Akvelon Task.Tests/
  FizzBuzzDetectorTests.cs
README.md
```

## How to Run

Run the commands below from the project root.

### Pass text as an argument

```powershell
dotnet run --project "Akvelon Task\Akvelon Task.csproj" -- "Mary had a little lamb"
```

The text after `--` is passed to the application as one input string.

### Start the interactive prompt

```powershell
dotnet run --project "Akvelon Task\Akvelon Task.csproj"
```

The application asks for one line of text, processes it, and prints the result:

```text
Enter text: Mary had a little lamb
Mary had Fizz little Buzz
count: 2
```

### Run from an IDE

1. Open `Akvelon Task.slnx` in Visual Studio, JetBrains Rider, or another IDE that supports
   the `.slnx` format.
2. Set `Akvelon Task` as the startup project.
3. Run the application and enter text when prompted, or pass the text as a run argument.

On macOS or Linux, replace the backslashes in project paths with forward slashes.

## Example

Input:

```text
Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow
```

Output:

```text
Mary had Fizz little Buzz
Fizz lamb, little Fizz
Buzz had Fizz little lamb
FizzBuzz fleece was Fizz as Buzz
```

The reported count is `9`.

## Using the Detector

```csharp
IFizzBuzzDetector detector = new FizzBuzzDetector();
FizzBuzzResult result = detector.GetOverlappings("Mary had a little lamb");

Console.WriteLine(result.Output);
Console.WriteLine(result.Count);
```

`GetOverlappings` throws `ArgumentNullException` for a null input and
`ArgumentOutOfRangeException` when the length is outside the supported range.

## Build and Test

```powershell
dotnet build "Akvelon Task\Akvelon Task.csproj"
dotnet test "Akvelon Task.Tests\Akvelon Task.Tests.csproj"
```

The test suite uses xUnit and covers the assignment sample, validation, replacement
positions, punctuation, whitespace, and input that should remain unchanged.

## Implementation Notes

- `IFizzBuzzDetector` defines the public contract.
- `FizzBuzzDetector` contains the validation and the single-pass text scan.
- `FizzBuzzResult` is an immutable result object containing `Output` and `Count`.
- `Program` handles console input and output only.
- The scanner walks the input once and appends to a `StringBuilder`, keeping the algorithm
  linear in the input length.
- Production types follow the Google C# style and include XML documentation.
- Tests follow the Arrange/Act/Assert structure.
