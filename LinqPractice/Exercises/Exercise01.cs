using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 1: Filtering Even Numbers
/// 
/// Practice Problem: Given a list of integers, return only the even numbers.
/// Purpose: This exercise helps you practice the Where() method, the most fundamental LINQ operator for filtering a sequence down to elements that satisfy a condition.
/// Given Input: numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }
/// Expected Output:
/// Filtering even numbers from the list:
/// Even Numbers: 2, 4, 6, 8, 10
/// Filtering completed successfully.
/// </summary>
public class Exercise01 : LinqExerciseBase
{
    public override int Number => 1;
    public override string Title => "Filtering Even Numbers";
    public override string Category => "Filtering";
    public override string Problem => @"Given a list of integers, return only the even numbers.";
    public override string Purpose => @"This exercise helps you practice the Where() method, the most fundamental LINQ operator for filtering a sequence down to elements that satisfy a condition.";
    public override string GivenInput => @"numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }";
    public override string ExpectedOutput => @"Filtering even numbers from the list:
Even Numbers: 2, 4, 6, 8, 10
Filtering completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use the Where() LINQ method with a lambda expression.",
        "Check each number using the modulus operator: n % 2 == 0.",
        "Call ToList() to convert the result into a list."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "numbers.Where(n => n % 2 == 0): Uses LINQ’s Where() method to keep only the elements that satisfy the condition, in this case, numbers divisible by 2 with no remainder.",
        "n % 2 == 0: The lambda expression checks each number for evenness.",
        ".ToList(): Converts the filtered LINQ query into a concrete List<int>."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqUtilities
{
    class EvenNumberFilter
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.WriteLine(""Filtering even numbers from the list:"");

            List<int> evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

            Console.WriteLine($""Even Numbers: {string.Join("", "", evenNumbers)}"");
            Console.WriteLine(""Filtering completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 1: Filtering Even Numbers
    /// </summary>
    public static List<int> Solve(List<int> numbers)
    {
            // TODO: Filter and return only the even numbers from 'numbers' using LINQ.
            return numbers.Where(n => n % 2 == 0).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<int> input1 = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            List<int> expected1 = [2, 4, 6, 8, 10];
            var actual1 = Solve(input1);
            if (!SequencesEqual(actual1, expected1))
                return ExerciseTestResult.Failure("Failed on sample list.", string.Join(", ", actual1), string.Join(", ", expected1));

            List<int> input2 = [13, 15, 17];
            List<int> expected2 = [];
            var actual2 = Solve(input2);
            if (!SequencesEqual(actual2, expected2))
                return ExerciseTestResult.Failure("Failed on list with no evens.", string.Join(", ", actual2), string.Join(", ", expected2));

            return ExerciseTestResult.Success("Filtered even numbers correctly!", string.Join(", ", actual1), string.Join(", ", expected1));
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
        Console.WriteLine($"=== Exercise 1: Filtering Even Numbers ===");
        Console.WriteLine($"Purpose: This exercise helps you practice the Where() method, the most fundamental LINQ operator for filtering a sequence down to elements that satisfy a condition.");
        Console.WriteLine();
        List<int> sampleInput = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput);
            Console.WriteLine($"Even numbers: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
