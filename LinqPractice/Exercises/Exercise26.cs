using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 26: Calculating Factorial with LINQ
/// 
/// Practice Problem: Use LINQ (Enumerable.Range and Aggregate) to calculate the factorial of a given number n.
/// Purpose: This exercise helps you practice combining Enumerable.Range() with the seeded overload of Aggregate(), which lets you specify an explicit starting value for the accumulation.
/// Given Input: n = 5
/// Expected Output:
/// Calculating the factorial of 5 using LINQ:
/// Factorial = 120
/// Calculation completed successfully.
/// </summary>
public class Exercise26 : LinqExerciseBase
{
    public override int Number => 26;
    public override string Title => "Calculating Factorial with LINQ";
    public override string Category => "Aggregation";
    public override string Problem => @"Use LINQ (Enumerable.Range and Aggregate) to calculate the factorial of a given number n.";
    public override string Purpose => @"This exercise helps you practice combining Enumerable.Range() with the seeded overload of Aggregate(), which lets you specify an explicit starting value for the accumulation.";
    public override string GivenInput => @"n = 5";
    public override string ExpectedOutput => @"Calculating the factorial of 5 using LINQ:
Factorial = 120
Calculation completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Enumerable.Range(1, n) to generate the numbers from 1 to n.",
        "Use the overload of Aggregate() that takes a seed value, starting at 1L.",
        "Multiply the accumulator by each number in the lambda: (accumulator, current) => accumulator * current."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "Enumerable.Range(1, n): Generates a sequence of integers from 1 up to n, exactly the numbers needed to compute a factorial.",
        "Aggregate(1L, (accumulator, current) => accumulator * current): Starts with a seed value of 1, then multiplies it by each number in the sequence in turn.",
        "The seed value 1L: Provides the starting point for the accumulation and also determines that the result type is long, allowing for larger factorial values than int could hold.",
        "Why a seed: This overload of Aggregate(), which accepts an explicit seed, is useful whenever the accumulation needs a specific starting value rather than just the sequence's first element."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class FactorialCalculator
    {
        static void Main(string[] args)
        {
            int n = 5;

            Console.WriteLine($""Calculating the factorial of {n} using LINQ:"");

            long factorial = Enumerable.Range(1, n).Aggregate(1L, (accumulator, current) => accumulator * current);

            Console.WriteLine($""Factorial = {factorial}"");
            Console.WriteLine(""Calculation completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 26: Calculating Factorial with LINQ
    /// </summary>
    public static int Solve(int n)
    {
            // TODO: Calculate factorial of n using Enumerable.Range and Aggregate.
            return Enumerable.Range(1, n).Aggregate((current, next) => current * next);
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            int expected = 120;
            var actual = Solve(5);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Calculated factorial correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 26: Calculating Factorial with LINQ ===");
        Console.WriteLine($"Purpose: This exercise helps you practice combining Enumerable.Range() with the seeded overload of Aggregate(), which lets you specify an explicit starting value for the accumulation.");
        Console.WriteLine();
        int sampleInput = 5;
        var result = Solve(sampleInput);
            Console.WriteLine($"Factorial of 5 = {result}");
        Console.WriteLine();
    }
}
