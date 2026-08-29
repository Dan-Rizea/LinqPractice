using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 21: Summing Squares of Odd Numbers
/// 
/// Practice Problem: Calculate the sum of the squares of all odd numbers in a list.
/// Purpose: This exercise helps you practice using Sum() with a selector, transforming and totaling values in a single step instead of chaining a separate Select() beforehand.
/// Given Input: numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }
/// Expected Output:
/// Calculating the sum of squares of all odd numbers:
/// Sum of Squares = 165
/// Calculation completed successfully.
/// </summary>
public class Exercise21 : LinqExerciseBase
{
    public override int Number => 21;
    public override string Title => "Summing Squares of Odd Numbers";
    public override string Category => "Aggregation";
    public override string Problem => @"Calculate the sum of the squares of all odd numbers in a list.";
    public override string Purpose => @"This exercise helps you practice using Sum() with a selector, transforming and totaling values in a single step instead of chaining a separate Select() beforehand.";
    public override string GivenInput => @"numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }";
    public override string ExpectedOutput => @"Calculating the sum of squares of all odd numbers:
Sum of Squares = 165
Calculation completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Where() to filter down to only the odd numbers first.",
        "Chain Sum() with a lambda that squares each number: n => n * n.",
        "Sum()'s selector overload lets you transform and total values in a single step."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "numbers.Where(n => n % 2 != 0): Filters the list down to only odd numbers first.",
        ".Sum(n => n * n): Squares each remaining number and adds all the squares together in a single step.",
        "Why this works: Combining a selector directly inside Sum() avoids needing a separate Select() call before it."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class SumOfSquaresCalculator
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine(""Calculating the sum of squares of all odd numbers:"");
            int sumOfSquares = numbers
                .Where(n => n % 2 != 0)
                .Sum(n => n * n);
            Console.WriteLine($""Sum of Squares = {sumOfSquares}"");
            Console.WriteLine(""Calculation completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 21: Summing Squares of Odd Numbers
    /// </summary>
    public static int Solve(List<int> numbers)
    {
            // TODO: Calculate the sum of squares of all odd numbers in the list.
            return numbers.Where(n => n % 2 == 1).Sum(n => n * n);
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<int> input = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            int expected = 165;
            var actual = Solve(input);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Calculated sum of squares correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 21: Summing Squares of Odd Numbers ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Sum() with a selector, transforming and totaling values in a single step instead of chaining a separate Select() beforehand.");
        Console.WriteLine();
        List<int> sampleInput = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        var result = Solve(sampleInput);
            Console.WriteLine($"Sum of Squares = {result}");
        Console.WriteLine();
    }
}
