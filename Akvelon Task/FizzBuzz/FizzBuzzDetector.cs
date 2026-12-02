using System;
using System.Text;

namespace Akvelon.Task {
  /// <summary>
  /// Default <see cref="IFizzBuzzDetector"/> implementation.
  /// </summary>
  public sealed class FizzBuzzDetector : IFizzBuzzDetector {
    private const int _minimumInputLength = 7;
    private const int _maximumInputLength = 100;
    private const int _fizzEvery = 3;
    private const int _buzzEvery = 5;
    private const string _fizz = "Fizz";
    private const string _buzz = "Buzz";
    private const string _fizzBuzz = "FizzBuzz";

    /// <inheritdoc/>
    public FizzBuzzResult GetOverlappings(string input) {
      ValidateInput(input);

      StringBuilder output = new StringBuilder(input.Length);
      int wordNumber = 0;
      int replacementCount = 0;
      int position = 0;

      while (position < input.Length) {
        if (char.IsWhiteSpace(input[position])) {
          output.Append(input[position]);
          position++;
          continue;
        }

        int tokenStart = position;
        while (position < input.Length && !char.IsWhiteSpace(input[position])) {
          position++;
        }

        ReadOnlySpan<char> token = input.AsSpan(tokenStart, position - tokenStart);
        if (!TryFindWordBounds(token, out int wordStart, out int wordEnd)) {
          output.Append(token);
          continue;
        }

        wordNumber++;
        string? replacement = GetReplacement(wordNumber);
        if (replacement is null) {
          output.Append(token);
          continue;
        }

        output.Append(token.Slice(0, wordStart));
        output.Append(replacement);
        output.Append(token.Slice(wordEnd + 1));
        replacementCount++;
      }

      return new FizzBuzzResult(output.ToString(), replacementCount);
    }

    /// <summary>
    /// Checks that the input can be processed.
    /// </summary>
    /// <param name="input">Text to check.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="input"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="input"/> is shorter than 7 or longer than 100 characters.
    /// </exception>
    private static void ValidateInput(string input) {
      if (input is null) {
        throw new ArgumentNullException(nameof(input));
      }
      if (input.Length < _minimumInputLength || input.Length > _maximumInputLength) {
        string message = $"Input length must be between {_minimumInputLength} and " +
            $"{_maximumInputLength} characters.";
        throw new ArgumentOutOfRangeException(nameof(input), input.Length, message);
      }
    }

    /// <summary>
    /// Finds the first and last letter or digit in a token.
    /// </summary>
    /// <param name="token">A part of the input without whitespace.</param>
    /// <param name="start">The index of the first letter or digit, or -1.</param>
    /// <param name="end">The index of the last letter or digit, or -1.</param>
    /// <returns>
    /// <see langword="true"/> when the token contains a letter or digit; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    private static bool TryFindWordBounds(
        ReadOnlySpan<char> token, out int start, out int end) {
      start = -1;
      end = -1;
      for (int i = 0; i < token.Length; i++) {
        if (!char.IsLetterOrDigit(token[i])) {
          continue;
        }
        if (start < 0) {
          start = i;
        }
        end = i;
      }
      return start >= 0;
    }

    /// <summary>
    /// Returns the replacement for a word position, or <see langword="null"/> if it stays.
    /// </summary>
    /// <param name="wordNumber">The 1-based position of the word.</param>
    /// <returns>
    /// The replacement word, or <see langword="null"/> when the word is unchanged.
    /// </returns>
    private static string? GetReplacement(int wordNumber) {
      bool isFizz = wordNumber % _fizzEvery == 0;
      bool isBuzz = wordNumber % _buzzEvery == 0;

      if (isFizz && isBuzz) {
        return _fizzBuzz;
      }
      if (isFizz) {
        return _fizz;
      }
      if (isBuzz) {
        return _buzz;
      }
      return null;
    }
  }
}
