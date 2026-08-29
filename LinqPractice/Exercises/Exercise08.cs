using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 8: Squaring a List of Numbers
/// 
/// Practice Problem: Take a list of integers and return a list of their squares.
/// Purpose: This exercise helps you practice the Select() method, LINQ's projection operator, used to transform each element of a sequence into a new value.
/// Given Input: numbers = new List<int> { 1, 2, 3, 4, 5 }
/// Expected Output:
/// Squaring each number in the list:
/// Squares: 1, 4, 9, 16, 25
/// Transformation completed successfully.
/// </summary>
public class Exercise08 : LinqExerciseBase
{
    public override int Number => 8;
    public override string Title => "Squaring a List of Numbers";
    public override string Category => "Projection";
    public override string Problem => @"Take a list of integers and return a list of their squares.";
    public override string Purpose => @"This exercise helps you practice the Select() method, LINQ's projection operator, used to transform each element of a sequence into a new value.";
    public override string GivenInput => @"numbers = new List<int> { 1, 2, 3, 4, 5 }";
    public override string ExpectedOutput => @"Squaring each number in the list:
Squares: 1, 4, 9, 16, 25
Transformation completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Select() instead of Where(), since you're transforming values rather than filtering them.",
        "The lambda should square each number: n => n * n.",
        "Convert the result to a list with ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "numbers.Select(n => n * n): Transforms each element in the list into a new value, in this case, its square, without changing the original list.",
        "n * n: The lambda expression squares each number as it passes through the projection.",
        ".ToList(): Converts the projected sequence into a new List<int>."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class NumberSquarer
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine(""Squaring each number in the list:"");
            List<int> squares = numbers.Select(n => n * n).ToList();
            Console.WriteLine($""Squares: {string.Join("", "", squares)}"");
            Console.WriteLine(""Transformation completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 8: Squaring a List of Numbers
    /// </summary>
    public static List<int> Solve(List<int> numbers)
    {
            // TODO: Transform each number into its square using Select().
            return numbers.Select(n => n * n).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<int> input = [1, 2, 3, 4, 5];
            List<int> expected = [1, 4, 9, 16, 25];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to square numbers.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Squared numbers correctly!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 8: Squaring a List of Numbers ===");
        Console.WriteLine($"Purpose: This exercise helps you practice the Select() method, LINQ's projection operator, used to transform each element of a sequence into a new value.");
        Console.WriteLine();
        List<int> sampleInput = [1, 2, 3, 4, 5];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput);
            Console.WriteLine($"Squared: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
