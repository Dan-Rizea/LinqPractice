using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 11: Converting Strings to Uppercase
/// 
/// Practice Problem: Transform a list of lowercase strings into uppercase.
/// Purpose: This exercise helps you practice using Select() to apply a simple transformation, calling a built-in string method, to every element in a sequence.
/// Given Input: words = new List<string> { "apple", "banana", "cherry" }
/// Expected Output:
/// Converting words to uppercase:
/// Result: APPLE, BANANA, CHERRY
/// Conversion completed successfully.
/// </summary>
public class Exercise11 : LinqExerciseBase
{
    public override int Number => 11;
    public override string Title => "Converting Strings to Uppercase";
    public override string Category => "Projection";
    public override string Problem => @"Transform a list of lowercase strings into uppercase.";
    public override string Purpose => @"This exercise helps you practice using Select() to apply a simple transformation, calling a built-in string method, to every element in a sequence.";
    public override string GivenInput => @"words = new List<string> { ""apple"", ""banana"", ""cherry"" }";
    public override string ExpectedOutput => @"Converting words to uppercase:
Result: APPLE, BANANA, CHERRY
Conversion completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Select() to transform each string.",
        "Call .ToUpper() on each word inside the lambda.",
        "Convert the result to a list with ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "words.Select(w => w.ToUpper()): Projects each string in the list into its uppercase equivalent.",
        "w.ToUpper(): Converts an individual string to uppercase within the lambda.",
        ".ToList(): Converts the transformed sequence into a new List<string>, leaving the original list unchanged."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class UppercaseConverter
    {
        static void Main(string[] args)
        {
            List<string> words = new List<string> { ""apple"", ""banana"", ""cherry"" };
            Console.WriteLine(""Converting words to uppercase:"");
            List<string> upperWords = words.Select(w => w.ToUpper()).ToList();
            Console.WriteLine($""Result: {string.Join("", "", upperWords)}"");
            Console.WriteLine(""Conversion completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 11: Converting Strings to Uppercase
    /// </summary>
    public static List<string> Solve(List<string> words)
    {
            // TODO: Convert each string to uppercase using Select().
            return words.Select(w => w.ToUpper()).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["apple", "banana", "cherry"];
            List<string> expected = ["APPLE", "BANANA", "CHERRY"];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to convert strings to uppercase.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Converted strings to uppercase successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 11: Converting Strings to Uppercase ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Select() to apply a simple transformation, calling a built-in string method, to every element in a sequence.");
        Console.WriteLine();
        List<string> sampleInput = ["apple", "banana", "cherry"];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput);
            Console.WriteLine($"Uppercase: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
