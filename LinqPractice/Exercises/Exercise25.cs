using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 25: Joining Words with Aggregate
/// 
/// Practice Problem: Use the Aggregate operator to concatenate a list of words into a single comma-separated sentence, without a trailing comma.
/// Purpose: This exercise helps you practice Aggregate(), which applies a function cumulatively over a sequence, carrying forward an accumulated result from one element to the next.
/// Given Input: words = new List<string> { "apple", "banana", "cherry", "date" }
/// Expected Output:
/// Joining words into a comma-separated sentence using Aggregate:
/// Result: apple, banana, cherry, date
/// Concatenation completed successfully.
/// </summary>
public class Exercise25 : LinqExerciseBase
{
    public override int Number => 25;
    public override string Title => "Joining Words with Aggregate";
    public override string Category => "Aggregation";
    public override string Problem => @"Use the Aggregate operator to concatenate a list of words into a single comma-separated sentence, without a trailing comma.";
    public override string Purpose => @"This exercise helps you practice Aggregate(), which applies a function cumulatively over a sequence, carrying forward an accumulated result from one element to the next.";
    public override string GivenInput => @"words = new List<string> { ""apple"", ""banana"", ""cherry"", ""date"" }";
    public override string ExpectedOutput => @"Joining words into a comma-separated sentence using Aggregate:
Result: apple, banana, cherry, date
Concatenation completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Aggregate() with a lambda that takes two parameters: the accumulated result so far and the next element.",
        "Combine them with (current, next) => current + \", \" + next.",
        "Since Aggregate() only inserts the separator between elements, there's no trailing comma to worry about."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "words.Aggregate((current, next) => ...): Applies a function cumulatively over the sequence, carrying forward an accumulated result from one element to the next.",
        "current: Holds the combined result built so far, starting as the first word in the list.",
        "next: Represents each subsequent word being folded into the accumulated result.",
        "current + \", \" + next: Appends a comma and space before adding each new word, naturally avoiding a trailing comma since the separator is only added between elements, never after the last one."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class WordJoiner
    {
        static void Main(string[] args)
        {
            List<string> words = new List<string> { ""apple"", ""banana"", ""cherry"", ""date"" };
            Console.WriteLine(""Joining words into a comma-separated sentence using Aggregate:"");
            string sentence = words.Aggregate((current, next) => current + "", "" + next);
            Console.WriteLine($""Result: {sentence}"");
            Console.WriteLine(""Concatenation completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 25: Joining Words with Aggregate
    /// </summary>
    public static string Solve(List<string> words)
    {
            // TODO: Join words into a comma-separated string using Aggregate().
            return words.Aggregate((w, next) => w + ", " + next);
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["apple", "banana", "cherry", "date"];
            string expected = "apple, banana, cherry, date";
            var actual = Solve(input);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected '{expected}' but got '{actual}'", actual, expected);
            return ExerciseTestResult.Success("Aggregated words into sentence successfully!", actual, expected);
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
        Console.WriteLine($"=== Exercise 25: Joining Words with Aggregate ===");
        Console.WriteLine($"Purpose: This exercise helps you practice Aggregate(), which applies a function cumulatively over a sequence, carrying forward an accumulated result from one element to the next.");
        Console.WriteLine();
        List<string> sampleInput = ["apple", "banana", "cherry", "date"];
        var result = Solve(sampleInput);
            Console.WriteLine($"Result: {result}");
        Console.WriteLine();
    }
}
