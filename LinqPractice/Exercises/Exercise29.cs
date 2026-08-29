using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 29: Multiplying Numbers with Aggregate
/// 
/// Practice Problem: Calculate the product of all non-zero numbers in an array.
/// Purpose: This exercise helps you practice using Aggregate() to compute a running product, since LINQ has no built-in Product() method the way it has Sum().
/// Given Input: numbers = new int[] { 2, 0, 3, 4, 0, 5 }
/// Expected Output:
/// Calculating the product of all non-zero numbers:
/// Product = 120
/// Calculation completed successfully.
/// </summary>
public class Exercise29 : LinqExerciseBase
{
    public override int Number => 29;
    public override string Title => "Multiplying Numbers with Aggregate";
    public override string Category => "Aggregation";
    public override string Problem => @"Calculate the product of all non-zero numbers in an array.";
    public override string Purpose => @"This exercise helps you practice using Aggregate() to compute a running product, since LINQ has no built-in Product() method the way it has Sum().";
    public override string GivenInput => @"numbers = new int[] { 2, 0, 3, 4, 0, 5 }";
    public override string ExpectedOutput => @"Calculating the product of all non-zero numbers:
Product = 120
Calculation completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Where() to filter out any zero values before multiplying.",
        "LINQ has no built-in Product() method, so use Aggregate() with a seed of 1L instead.",
        "Multiply the accumulator by each number in the lambda: (accumulator, current) => accumulator * current."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "numbers.Where(n => n != 0): Filters out any zero values first, since multiplying by zero would collapse the entire product to zero.",
        ".Aggregate(1L, (accumulator, current) => accumulator * current): Starts with a seed value of 1 and multiplies it by each remaining number in turn.",
        "The seed value of 1: Ensures the multiplication starts correctly, since 1 is the multiplicative identity, just as 0 is used as the seed for a sum.",
        "Why Aggregate(): There's no built-in Product() method in LINQ, so Aggregate() is the standard way to compute a running product."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class ProductCalculator
    {
        static void Main(string[] args)
        {
            int[] numbers = { 2, 0, 3, 4, 0, 5 };

            Console.WriteLine(""Calculating the product of all non-zero numbers:"");

            long product = numbers
                .Where(n => n != 0)
                .Aggregate(1L, (accumulator, current) => accumulator * current);

            Console.WriteLine($""Product = {product}"");
            Console.WriteLine(""Calculation completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 29: Multiplying Numbers with Aggregate
    /// </summary>
    public static int Solve(int[] numbers)
    {
            // TODO: Calculate the product of all non-zero numbers using Aggregate.
            return numbers.Where(n => n != 0).Aggregate((c, n) => c * n);
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            int[] input = [2, 0, 3, 4, 0, 5];
            int expected = 120;
            var actual = Solve(input);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Calculated product with Aggregate correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 29: Multiplying Numbers with Aggregate ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Aggregate() to compute a running product, since LINQ has no built-in Product() method the way it has Sum().");
        Console.WriteLine();
        int[] sampleInput = [2, 0, 3, 4, 0, 5];
        var result = Solve(sampleInput);
        Console.WriteLine($"Product = {result}");
        Console.WriteLine();
    }
}
