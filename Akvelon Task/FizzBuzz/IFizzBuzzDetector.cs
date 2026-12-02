using System;

namespace Akvelon.Task {
  /// <summary>
  /// Replaces FizzBuzz words in a piece of text.
  /// </summary>
  public interface IFizzBuzzDetector {
    /// <summary>
    /// Replaces every third word with <c>Fizz</c>, every fifth word with <c>Buzz</c>, and
    /// every word that is a multiple of both with <c>FizzBuzz</c>.
    /// </summary>
    /// <remarks>
    /// Words are separated by whitespace. A token counts as a word when it contains at least
    /// one letter or digit. Punctuation around a word is kept, and punctuation inside a token
    /// is treated as part of the word.
    /// </remarks>
    /// <param name="input">Text to process.</param>
    /// <returns>The rewritten text and the number of replaced words.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="input"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="input"/> is shorter than 7 or longer than 100 characters.
    /// </exception>
    FizzBuzzResult GetOverlappings(string input);
  }
}
