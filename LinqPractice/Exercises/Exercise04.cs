using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 4: Finding the Top 3 Unique Numbers
/// 
/// Practice Problem: From an array of integers, select the top 3 highest unique values.
/// Purpose: This exercise helps you practice chaining multiple LINQ methods together, Distinct(), OrderByDescending(), and Take(), to build a multi-step query.
/// Given Input: numbers = new int[] { 50, 20, 50, 80, 80, 10, 30, 90 }
/// Expected Output:
/// Finding the top 3 highest unique values:
/// Top 3 Unique Numbers: 90, 80, 50
/// Search completed successfully.
/// </summary>
public class Exercise04 : LinqExerciseBase
{
    public override int Number => 4;
    public override string Title => "Finding the Top 3 Unique Numbers";
    public override string Category => "Filtering & Sorting";
    public override string Problem => @"From an array of integers, select the top 3 highest unique values.";
    public override string Purpose => @"This exercise helps you practice chaining multiple LINQ methods together, Distinct(), OrderByDescending(), and Take(), to build a multi-step query.";
    public override string GivenInput => @"numbers = new int[] { 50, 20, 50, 80, 80, 10, 30, 90 }";
    public override string ExpectedOutput => @"Finding the top 3 highest unique values:
Top 3 Unique Numbers: 90, 80, 50
Search completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Distinct() first to remove duplicate values.",
        "Chain OrderByDescending() to sort the unique values from highest to lowest.",
        "Use Take(3) to grab the top three, then convert with ToArray() or ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "numbers.Distinct(): Removes duplicate values from the array first, so repeated numbers like 50 and 80 only count once.",
        ".OrderByDescending(n => n): Sorts the remaining unique values from highest to lowest.",
        ".Take(3): Selects only the first three values from the sorted sequence, the three highest unique numbers.",
        ".ToArray(): Converts the final LINQ query into a concrete array."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class TopUniqueNumbersFinder
    {
        static void Main(string[] args)
        {
            int[] numbers = { 50, 20, 50, 80, 80, 10, 30, 90 };

            Console.WriteLine(""Finding the top 3 highest unique values:"");

            int[] topThree = numbers.Distinct().OrderByDescending(n => n).Take(3).ToArray();

            Console.WriteLine($""Top 3 Unique Numbers: {string.Join("", "", topThree)}"");
            Console.WriteLine(""Search completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 4: Finding the Top 3 Unique Numbers
    /// </summary>
    public static List<int> Solve(int[] numbers, int count = 3)
    {
            // TODO: Extract top 'count' unique numbers ordered from largest to smallest.
            return numbers.Distinct().OrderByDescending(o => o).Take(count).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            int[] input = [50, 20, 50, 80, 80, 10, 30, 90];
            List<int> expected = [90, 80, 50];
            var actual = Solve(input, 3);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to get top 3 unique numbers.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Found top 3 unique numbers!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 4: Finding the Top 3 Unique Numbers ===");
        Console.WriteLine($"Purpose: This exercise helps you practice chaining multiple LINQ methods together, Distinct(), OrderByDescending(), and Take(), to build a multi-step query.");
        Console.WriteLine();
        int[] sampleInput = [50, 20, 50, 80, 80, 10, 30, 90];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput, 3);
            Console.WriteLine($"Top 3 Unique: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
