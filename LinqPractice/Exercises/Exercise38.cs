using System.Runtime.InteropServices;
using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 38: Finding the Most Frequent Number
/// 
/// Practice Problem: Find the most frequently occurring integer in an array.
/// Purpose: This exercise helps you practice combining GroupBy(), OrderByDescending(), and First() to identify the group with the highest count.
/// Given Input: numbers = new int[] { 1, 3, 2, 3, 4, 3, 2, 5, 3 }
/// Expected Output:
/// Finding the most frequently occurring number:
/// Most Frequent Number: 3
/// Search completed successfully.
/// </summary>
public class Exercise38 : LinqExerciseBase
{
    public override int Number => 38;
    public override string Title => "Finding the Most Frequent Number";
    public override string Category => "Grouping";
    public override string Problem => @"Find the most frequently occurring integer in an array.";
    public override string Purpose => @"This exercise helps you practice combining GroupBy(), OrderByDescending(), and First() to identify the group with the highest count.";
    public override string GivenInput => @"numbers = new int[] { 1, 3, 2, 3, 4, 3, 2, 5, 3 }";
    public override string ExpectedOutput => @"Finding the most frequently occurring number:
Most Frequent Number: 3
Search completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use GroupBy() with a lambda that groups each number by itself: n => n.",
        "Sort the resulting groups by group.Count() in descending order.",
        "Take the first group with First(), then access its Key property to get the actual number."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "numbers.GroupBy(n => n): Groups every occurrence of each number together.",
        ".OrderByDescending(group => group.Count()): Sorts the groups by how many elements they each contain, largest group first.",
        ".First(): Selects the group with the highest count, the most frequent number.",
        ".Key: Extracts the actual number value from the winning group, since Key holds the value that was grouped on."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class MostFrequentElementFinder
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 3, 2, 3, 4, 3, 2, 5, 3 };

            Console.WriteLine(""Finding the most frequently occurring number:"");

            int mostFrequent = numbers
                .GroupBy(n => n)
                .OrderByDescending(group => group.Count())
                .First()
                .Key;

            Console.WriteLine($""Most Frequent Number: {mostFrequent}"");
            Console.WriteLine(""Search completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 38: Finding the Most Frequent Number
    /// </summary>
    public static int Solve(int[] numbers)
    {
            // TODO: Find the most frequently occurring number using GroupBy and OrderByDescending.
            return numbers.GroupBy(n => n).OrderByDescending(ng => ng.Count()).First().First();;
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            int[] input = [1, 3, 2, 3, 4, 3, 2, 5, 3];
            int expected = 3;
            var actual = Solve(input);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Found most frequent number correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 38: Finding the Most Frequent Number ===");
        Console.WriteLine($"Purpose: This exercise helps you practice combining GroupBy(), OrderByDescending(), and First() to identify the group with the highest count.");
        Console.WriteLine();
        int[] sampleInput = [1, 3, 2, 3, 4, 3, 2, 5, 3];
        var result = Solve(sampleInput);
            Console.WriteLine($"Most Frequent Number: {result}");
        Console.WriteLine();
    }
}
