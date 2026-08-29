using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 10: Finding the Last Match
/// 
/// Practice Problem: Find the last word in a list that ends with the letter 'e'.
/// Purpose: This exercise helps you practice using LastOrDefault() to find the final element matching a condition, scanning the sequence for every match but keeping only the last one.
/// Given Input: words = new List<string> { "apple", "banana", "grape", "cherry", "orange", "kiwi" }
/// Expected Output:
/// Finding the last word that ends with the letter 'e':
/// Result: orange
/// Search completed successfully.
/// </summary>
public class Exercise10 : LinqExerciseBase
{
    public override int Number => 10;
    public override string Title => "Finding the Last Match";
    public override string Category => "Element Operators";
    public override string Problem => @"Find the last word in a list that ends with the letter 'e'.";
    public override string Purpose => @"This exercise helps you practice using LastOrDefault() to find the final element matching a condition, scanning the sequence for every match but keeping only the last one.";
    public override string GivenInput => @"words = new List<string> { ""apple"", ""banana"", ""grape"", ""cherry"", ""orange"", ""kiwi"" }";
    public override string ExpectedOutput => @"Finding the last word that ends with the letter 'e':
Result: orange
Search completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use LastOrDefault() to find the last matching element instead of the first.",
        "The condition should check w.EndsWith(\"e\").",
        "LastOrDefault() safely returns null (for strings) if no match is found, rather than throwing an exception."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "words.LastOrDefault(w => w.EndsWith(\"e\")): Scans the list for every word ending in \"e\", but keeps only the last one found instead of the first.",
        "w.EndsWith(\"e\"): Checks whether each string's final character is \"e\".",
        "LastOrDefault() (instead of Last()): Returns null instead of throwing an exception if no word in the list matched the condition, since string is a reference type."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class LastMatchingWordFinder
    {
        static void Main(string[] args)
        {
            List<string> words = new List<string> { ""apple"", ""banana"", ""grape"", ""cherry"", ""orange"", ""kiwi"" };
            Console.WriteLine(""Finding the last word that ends with the letter 'e':"");
            string result = words.LastOrDefault(w => w.EndsWith(""e""));
            Console.WriteLine($""Result: {result}"");
            Console.WriteLine(""Search completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 10: Finding the Last Match
    /// </summary>
    public static string Solve(List<string> words, int minLength = 5)
    {
            // TODO: Find the last word longer than minLength using Last().
            return words.Last(w => w.Length > minLength);
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["apple", "banana", "grape", "cherry", "orange", "kiwi"];
            string expected = "orange";
            var actual = Solve(input, 5);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual, expected);
            return ExerciseTestResult.Success("Found last match correctly!", actual, expected);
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
        Console.WriteLine($"=== Exercise 10: Finding the Last Match ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using LastOrDefault() to find the final element matching a condition, scanning the sequence for every match but keeping only the last one.");
        Console.WriteLine();
        List<string> sampleInput = ["apple", "banana", "grape", "cherry", "orange", "kiwi"];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput, 5);
            Console.WriteLine($"Last word > 5 chars: {result}");
        Console.WriteLine();
    }
}
