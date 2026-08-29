using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 19: Flattening a 2D Array
/// 
/// Practice Problem: Flatten a 2D integer array (int[][]) into a 1D sequence of integers.
/// Purpose: This exercise helps you practice using SelectMany() on a jagged array, where each row can have a different length, to produce one flat sequence.
/// Given Input: matrix = { {1, 2, 3}, {4, 5}, {6, 7, 8, 9} }
/// Expected Output:
/// Flattening a jagged 2D array into a single sequence:
/// Flattened: 1, 2, 3, 4, 5, 6, 7, 8, 9
/// Flattening completed successfully.
/// </summary>
public class Exercise19 : LinqExerciseBase
{
    public override int Number => 19;
    public override string Title => "Flattening a 2D Array";
    public override string Category => "Projection";
    public override string Problem => @"Flatten a 2D integer array (int[][]) into a 1D sequence of integers.";
    public override string Purpose => @"This exercise helps you practice using SelectMany() on a jagged array, where each row can have a different length, to produce one flat sequence.";
    public override string GivenInput => @"matrix = { {1, 2, 3}, {4, 5}, {6, 7, 8, 9} }";
    public override string ExpectedOutput => @"Flattening a jagged 2D array into a single sequence:
Flattened: 1, 2, 3, 4, 5, 6, 7, 8, 9
Flattening completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use SelectMany() to flatten the array of arrays into a single sequence.",
        "The lambda can simply return each row directly: row => row.",
        "Convert the result to an array with ToArray()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "int[][] matrix: A jagged array, an array where each row is itself a separate array, and rows can have different lengths.",
        "matrix.SelectMany(row => row): Combines every row's elements into a single flat sequence, rather than a sequence of arrays.",
        "row => row: Since each row is already a sequence of integers, the lambda simply returns it directly for SelectMany() to flatten.",
        ".ToArray(): Converts the flattened sequence into a single one-dimensional int array."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class MatrixFlattener
    {
        static void Main(string[] args)
        {
            int[][] matrix =
            {
                new int[] { 1, 2, 3 },
                new int[] { 4, 5 },
                new int[] { 6, 7, 8, 9 }
            };

            Console.WriteLine(""Flattening a jagged 2D array into a single sequence:"");

            int[] flattened = matrix.SelectMany(row => row).ToArray();

            Console.WriteLine($""Flattened: {string.Join("", "", flattened)}"");
            Console.WriteLine(""Flattening completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 19: Flattening a 2D Array
    /// </summary>
    public static int[] Solve(int[][] matrix)
    {
            // TODO: Flatten the jagged 2D array into a 1D sequence using SelectMany.
            return matrix.SelectMany(m => m).ToArray();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            int[][] input = [ [1, 2, 3], [4, 5], [6, 7, 8, 9] ];
            int[] expected = [1, 2, 3, 4, 5, 6, 7, 8, 9];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to flatten 2D array.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Flattened 2D array successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 19: Flattening a 2D Array ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using SelectMany() on a jagged array, where each row can have a different length, to produce one flat sequence.");
        Console.WriteLine();
        int[][] sampleInput = [ [1, 2, 3], [4, 5], [6, 7, 8, 9] ];
        var result = Solve(sampleInput);
            Console.WriteLine($"Flattened: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
