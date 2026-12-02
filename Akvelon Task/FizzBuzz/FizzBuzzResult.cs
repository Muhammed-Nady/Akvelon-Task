using System;

namespace Akvelon.Task {
  /// <summary>
  /// Holds the text produced by <see cref="FizzBuzzDetector"/> and the number of replacements
  /// </summary>
  public sealed class FizzBuzzResult {
    /// <summary>
    /// Gets the text after FizzBuzz replacements.
    /// </summary>
    public string Output { get; }

    /// <summary>
    /// Gets the number of words that were replaced. A FizzBuzz replacement adds one
    /// </summary>
    public int Count { get; }

    /// <summary>
    /// Creates a result from rewritten text and a replacement count
    /// </summary>
    /// <param name="output">Text after replacements</param>
    /// <param name="count">Number of replaced words</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="output"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="count"/> is negative
    /// </exception>
    public FizzBuzzResult(string output, int count) {
      if (output is null) {
        throw new ArgumentNullException(nameof(output));
      }
      if (count < 0) {
        throw new ArgumentOutOfRangeException(nameof(count), count, "Count cannot be negative.");
      }
      Output = output;
      Count = count;
    }
  }
}
