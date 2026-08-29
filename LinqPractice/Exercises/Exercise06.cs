using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 6: Finding Fruits Starting with A
/// 
/// Practice Problem: Find all fruits in a string array that start with the letter ‘A’ (case-insensitive).
/// Purpose: This exercise helps you practice combining Where() with StartsWith() and a case-insensitive comparison option, so casing differences don’t affect the match.
/// Given Input: fruits = new string[] { "apple", "Banana", "Avocado", "cherry", "apricot", "Mango" }
/// Expected Output:
/// Finding fruits that start with the letter 'A':
/// Fruits: apple, Avocado, apricot
/// Search completed successfully.
/// </summary>
public class Exercise06 : LinqExerciseBase
{
    public override int Number => 6;
    public override string Title => "Finding Fruits Starting with A";
    public override string Category => "Filtering";
    public override string Problem => @"Find all fruits in a string array that start with the letter ‘A’ (case-insensitive).";
    public override string Purpose => @"This exercise helps you practice combining Where() with StartsWith() and a case-insensitive comparison option, so casing differences don’t affect the match.";
    public override string GivenInput => @"fruits = new string[] { ""apple"", ""Banana"", ""Avocado"", ""cherry"", ""apricot"", ""Mango"" }";
    public override string ExpectedOutput => @"Finding fruits that start with the letter 'A':
Fruits: apple, Avocado, apricot
Search completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Where() with a lambda that calls StartsWith(\"A\", ...) on each fruit.",
        "Pass StringComparison.OrdinalIgnoreCase as the second argument to make the check case-insensitive.",
        "Convert the result to an array or list as needed."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "fruits.Where(f => f.StartsWith(\"A\", StringComparison.OrdinalIgnoreCase)): Filters the array to keep only strings that begin with “A”, ignoring whether the actual letter is upper or lower case.",
        "StringComparison.OrdinalIgnoreCase: Tells StartsWith() to treat “a” and “A” as equivalent during the comparison.",
        "Why this matters: Without this comparison option, StartsWith() would be case-sensitive by default and miss lowercase entries like “apple”."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class FruitFinder
    {
        static void Main(string[] args)
        {
            string[] fruits = { ""apple"", ""Banana"", ""Avocado"", ""cherry"", ""apricot"", ""Mango"" };

            Console.WriteLine(""Finding fruits that start with the letter 'A':"");

            string[] aFruits = fruits
                .Where(f => f.StartsWith(""A"", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            Console.WriteLine($""Fruits: {string.Join("", "", aFruits)}"");
            Console.WriteLine(""Search completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 6: Finding Fruits Starting with A
    /// </summary>
    public static List<string> Solve(string[] fruits)
    {
        // TODO: Filter fruits starting with letter 'A' or 'a' (case-insensitive).
        return fruits.Where(f => f.StartsWith('a') || f.StartsWith('A')).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            string[] input = ["apple", "Banana", "Avocado", "cherry", "apricot", "Mango"];
            List<string> expected = ["apple", "Avocado", "apricot"];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to filter fruits starting with A.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Filtered fruits starting with A!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 6: Finding Fruits Starting with A ===");
        Console.WriteLine($"Purpose: This exercise helps you practice combining Where() with StartsWith() and a case-insensitive comparison option, so casing differences don’t affect the match.");
        Console.WriteLine();
        string[] sampleInput = ["apple", "Banana", "Avocado", "cherry", "apricot", "Mango"];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput);
            Console.WriteLine($"Fruits starting with A: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
