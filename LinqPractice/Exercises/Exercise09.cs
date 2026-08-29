using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 9: Finding the First Match
/// 
/// Practice Problem: Find the first number in a list that is divisible by 7. Return a default value if none exist.
/// Purpose: This exercise helps you practice using FirstOrDefault() instead of First(), so your program doesn't throw an exception when no element matches the condition.
/// Given Input: numbers = new List<int> { 10, 15, 22, 33, 41, 50 }
/// Expected Output:
/// Finding the first number divisible by 7:
/// Result: 0
/// Search completed successfully.
/// </summary>
public class Exercise09 : LinqExerciseBase
{
    public override int Number => 9;
    public override string Title => "Finding the First Match";
    public override string Category => "Element Operators";
    public override string Problem => @"Find the first number in a list that is divisible by 7. Return a default value if none exist.";
    public override string Purpose => @"This exercise helps you practice using FirstOrDefault() instead of First(), so your program doesn't throw an exception when no element matches the condition.";
    public override string GivenInput => @"numbers = new List<int> { 10, 15, 22, 33, 41, 50 }";
    public override string ExpectedOutput => @"Finding the first number divisible by 7:
Result: 0
Search completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use FirstOrDefault() instead of First(), since a match isn't guaranteed to exist.",
        "The condition should check n % 7 == 0.",
        "If no element matches, FirstOrDefault() returns the type's default value (0 for int) instead of throwing an exception."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "numbers.FirstOrDefault(n => n % 7 == 0): Searches for the first number in the list matching the condition, and returns that value if found.",
        "No match found: None of the numbers in this list are evenly divisible by 7.",
        "Fallback behavior: Since int is a value type, FirstOrDefault() falls back to its default value, 0, instead of throwing an exception like First() would.",
        "Why this matters: This makes FirstOrDefault() a safer choice than First() whenever a match isn't guaranteed to exist."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class FirstDivisibleFinder
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 10, 15, 22, 33, 41, 50 };
            Console.WriteLine(""Finding the first number divisible by 7:"");
            int result = numbers.FirstOrDefault(n => n % 7 == 0);
            Console.WriteLine($""Result: {result}"");
            Console.WriteLine(""Search completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 9: Finding the First Match
    /// </summary>
    public static int Solve(List<int> numbers)
    {
            // TODO: Find the first odd number strictly greater than 25 using First().
            return numbers.SkipWhile(n => n <= 25).First();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<int> input = [10, 15, 22, 33, 41, 50];
            int expected = 33;
            var actual = Solve(input);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Found first match correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 9: Finding the First Match ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using FirstOrDefault() instead of First(), so your program doesn't throw an exception when no element matches the condition.");
        Console.WriteLine();
        List<int> sampleInput = [10, 15, 22, 33, 41, 50];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput);
            Console.WriteLine($"First odd number > 25: {result}");
        Console.WriteLine();
    }
}
