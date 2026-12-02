using System;
using Akvelon.Task;
using Xunit;

namespace Akvelon.Task.Tests {
  /// <summary>
  /// Tests for <see cref="FizzBuzzDetector"/>.
  /// </summary>
  public sealed class FizzBuzzDetectorTests {
    private readonly IFizzBuzzDetector _detector = new FizzBuzzDetector();

    /// <summary>
    /// Checks the sample from the assignment
    /// </summary>
    [Fact]
    public void HandlesTaskSample() {
      // Arrange
      const string input =
          "Mary had a little lamb\n" +
          "Little lamb, little lamb\n" +
          "Mary had a little lamb\n" +
          "It's fleece was white as snow";
      const string expected =
          "Mary had Fizz little Buzz\n" +
          "Fizz lamb, little Fizz\n" +
          "Buzz had Fizz little lamb\n" +
          "FizzBuzz fleece was Fizz as Buzz";

      // Act
      FizzBuzzResult result = _detector.GetOverlappings(input);

      // Assert
      Assert.Equal(100, input.Length);
      Assert.Equal(expected, result.Output);
      Assert.Equal(9, result.Count);
    }

    /// <summary>
    /// Rejects a null input
    /// </summary>
    [Fact]
    public void RejectsNullInput() {
      // Arrange
      const string? input = null;

      // Act
      Exception? exception = Record.Exception(() => _detector.GetOverlappings(input!));

      // Assert
      ArgumentNullException nullException = Assert.IsType<ArgumentNullException>(exception);
      Assert.Equal("input", nullException.ParamName);
    }

    /// <summary>
    /// Rejects text outside the supported length range.
    /// </summary>
    /// <param name="length">Length of the text to try.</param>
    [Theory]
    [InlineData(6)]
    [InlineData(101)]
    public void RejectsInputOutsideLengthRange(int length) {
      // Arrange
      string input = new string('a', length);

      // Act
      Exception? exception = Record.Exception(() => _detector.GetOverlappings(input));

      // Assert
      ArgumentOutOfRangeException rangeException =
          Assert.IsType<ArgumentOutOfRangeException>(exception);
      Assert.Equal("input", rangeException.ParamName);
    }

    /// <summary>
    /// Replaces the third and fifth words with Fizz and Buzz.
    /// </summary>
    /// <param name="input">Text to process.</param>
    /// <param name="expected">Expected output text.</param>
    /// <param name="expectedCount">Expected number of replacements.</param>
    [Theory]
    [InlineData("one two three four", "one two Fizz four", 1)]
    [InlineData("one two three four five", "one two Fizz four Buzz", 2)]
    [InlineData("one two 123 four", "one two Fizz four", 1)]
    public void ReplacesWordsAtFizzBuzzPositions(
        string input, string expected, int expectedCount) {
      // Arrange
      string text = input;

      // Act
      FizzBuzzResult result = _detector.GetOverlappings(text);

      // Assert
      Assert.Equal(expected, result.Output);
      Assert.Equal(expectedCount, result.Count);
    }

    /// <summary>
    /// Replaces the fifteenth word with FizzBuzz and counts it oncee
    /// </summary>
    [Fact]
    public void ReplacesFifteenthWordWithFizzBuzz() {
      // Arrange
      const string input = "a a a a a a a a a a a a a a a";
      const string expected = "a a Fizz a Buzz Fizz a a Fizz Buzz a Fizz a a FizzBuzz";

      // Act
      FizzBuzzResult result = _detector.GetOverlappings(input);

      // Assert
      Assert.Equal(expected, result.Output);
      Assert.Equal(7, result.Count);
    }

    /// <summary>
    /// Leaves text unchanged when no word needs a replacement.
    /// </summary>
    /// <param name="input">Text to process.</param>
    [Theory]
    [InlineData("one two")]
    [InlineData("       ")]
    public void LeavesTextUnchangedWhenNoReplacementApplies(string input) {
      // Arrange
      string text = input;

      // Act
      FizzBuzzResult result = _detector.GetOverlappings(text);

      // Assert
      Assert.Equal(input, result.Output);
      Assert.Equal(0, result.Count);
    }
  }
}
