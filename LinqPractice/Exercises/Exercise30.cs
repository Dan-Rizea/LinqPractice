using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 30: Finding the Longest Word
/// 
/// Practice Problem: Find the longest word in an array of strings using MaxBy.
/// Purpose: This exercise helps you practice using MaxBy(), which returns the original element with the largest selected value, rather than Max(), which only returns the value itself.
/// Given Input: words = new string[] { "cat", "elephant", "dog", "hippopotamus", "ox" }
/// Expected Output:
/// Finding the longest word in the array:
/// Longest Word: hippopotamus
/// Search completed successfully.
/// </summary>
public class Exercise30 : LinqExerciseBase
{
    public override int Number => 30;
    public override string Title => "Finding the Longest Word";
    public override string Category => "Aggregation";
    public override string Problem => @"Find the longest word in an array of strings using MaxBy.";
    public override string Purpose => @"This exercise helps you practice using MaxBy(), which returns the original element with the largest selected value, rather than Max(), which only returns the value itself.";
    public override string GivenInput => @"words = new string[] { ""cat"", ""elephant"", ""dog"", ""hippopotamus"", ""ox"" }";
    public override string ExpectedOutput => @"Finding the longest word in the array:
Longest Word: hippopotamus
Search completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use MaxBy() with a lambda selecting the Length property: w => w.Length.",
        "Unlike Max(), MaxBy() returns the original element, not just the maximum value.",
        "This directly gives you the longest word itself, not just its length."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "words.MaxBy(w => w.Length): Scans the array and returns the element that produces the largest value for the given selector, in this case, the word with the greatest Length.",
        "Difference from Max(): Unlike Max(), which would return the largest Length value itself (a number), MaxBy() returns the original element that has that maximum value.",
        "Why this matters: This makes MaxBy() the more direct choice whenever you need the item itself, rather than just the value used to compare it."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class LongestWordFinder
    {
        static void Main(string[] args)
        {
            string[] words = { ""cat"", ""elephant"", ""dog"", ""hippopotamus"", ""ox"" };

            Console.WriteLine(""Finding the longest word in the array:"");

            string longestWord = words.MaxBy(w => w.Length);

            Console.WriteLine($""Longest Word: {longestWord}"");
            Console.WriteLine(""Search completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 30: Finding the Longest Word
    /// </summary>
    public static string Solve(string[] words)
    {
            // TODO: Find the longest word in the array using MaxBy.
            return words.MaxBy(w => w.Length) ?? "";
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            string[] input = ["cat", "elephant", "dog", "hippopotamus", "ox"];
            string expected = "hippopotamus";
            var actual = Solve(input);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual, expected);
            return ExerciseTestResult.Success("Found longest word correctly!", actual, expected);
        }
        catch (NotImplementedException)
        {
            return ExerciseTestResult.Pending();
        }
        catch (Exception ex)
        {
            return ExerciseTestResult.Failure($"Exception occurred: {ex.Message}");
        }
    }

    public override void RunSample()
    {
        Console.WriteLine($"=== Exercise 30: Finding the Longest Word ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using MaxBy(), which returns the original element with the largest selected value, rather than Max(), which only returns the value itself.");
        Console.WriteLine();
        string[] sampleInput = ["cat", "elephant", "dog", "hippopotamus", "ox"];
        var result = Solve(sampleInput);
            Console.WriteLine($"Longest Word: {result}");
        Console.WriteLine();
    }
}
