using System;

namespace Akvelon.Task {
  /// <summary>
  /// Console entry point for the FizzBuzz detector.
  /// </summary>
  internal static class Program {
    /// <summary>
    /// Processes text from the command line or the console and prints the result.
    /// </summary>
    /// <param name="args">Words that form the input when arguments are supplied.</param>
    /// <returns>0 when the input was processed; 1 when it was missing or invalid.</returns>
    private static int Main(string[] args) {
      IFizzBuzzDetector detector = new FizzBuzzDetector();
      string? input = ReadInput(args);
      if (input is null) {
        return 1;
      }

      try {
        FizzBuzzResult result = detector.GetOverlappings(input);
        Console.WriteLine(result.Output);
        Console.WriteLine($"count: {result.Count}");
        return 0;
      } catch (ArgumentException exception) {
        Console.Error.WriteLine($"Error: {exception.Message}");
        return 1;
      }
    }

    /// <summary>
    /// Returns text from the arguments, or asks for one line when there are no arguments.
    /// </summary>
    /// <param name="args">Command-line arguments to join with spaces.</param>
    /// <returns>The input text, or <see langword="null"/> when nothing was entered.</returns>
    private static string? ReadInput(string[] args) {
      if (args.Length > 0) {
        return string.Join(" ", args);
      }

      Console.Write("Enter text: ");
      string? input = Console.ReadLine();
      if (string.IsNullOrEmpty(input)) {
        Console.Error.WriteLine("Error: no input was provided.");
        return null;
      }
      return input;
    }
  }
}
