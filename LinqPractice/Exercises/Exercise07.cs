using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 7: Filtering Ages in a Range
/// 
/// Practice Problem: Given a list of employee ages, find all employees between the ages of 25 and 35 (inclusive).
/// Purpose: This exercise helps you practice combining two conditions inside a single Where() lambda using the logical && operator.
/// Given Input: ages = new List<int> { 22, 25, 30, 35, 40, 28, 19, 33 }
/// Expected Output:
/// Finding employees aged between 25 and 35 (inclusive):
/// Ages: 25, 30, 35, 28, 33
/// Range filtering completed successfully.
/// </summary>
public class Exercise07 : LinqExerciseBase
{
    public override int Number => 7;
    public override string Title => "Filtering Ages in a Range";
    public override string Category => "Filtering";
    public override string Problem => @"Given a list of employee ages, find all employees between the ages of 25 and 35 (inclusive).";
    public override string Purpose => @"This exercise helps you practice combining two conditions inside a single Where() lambda using the logical && operator.";
    public override string GivenInput => @"ages = new List<int> { 22, 25, 30, 35, 40, 28, 19, 33 }";
    public override string ExpectedOutput => @"Finding employees aged between 25 and 35 (inclusive):
Ages: 25, 30, 35, 28, 33
Range filtering completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Where() with a lambda that checks two conditions combined with &&.",
        "The condition should be age >= 25 && age  to make both boundary values inclusive.",
        "Convert the result to a list with ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "ages.Where(age => age >= 25 && age <= 35): Keeps only the ages that fall within the inclusive range, using two comparisons combined with &&.",
        "age >= 25 && age <= 35: Both conditions must be true for an age to be included; \"inclusive\" means the boundary values 25 and 35 themselves qualify.",
        ".ToList(): Converts the filtered sequence into a List<int>."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class AgeRangeFilter
    {
        static void Main(string[] args)
        {
            List<int> ages = new List<int> { 22, 25, 30, 35, 40, 28, 19, 33 };
            Console.WriteLine(""Finding employees aged between 25 and 35 (inclusive):"");
            List<int> inRange = ages.Where(age => age >= 25 && age <= 35).ToList();
            Console.WriteLine($""Ages: {string.Join("", "", inRange)}"");
            Console.WriteLine(""Range filtering completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 7: Filtering Ages in a Range
    /// </summary>
    public static List<int> Solve(List<int> ages, int minAge = 25, int maxAge = 35)
    {
            // TODO: Filter ages that are between minAge and maxAge (inclusive).
            return ages.Where(a => a >= minAge && a <= maxAge).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<int> input = [22, 25, 30, 35, 40, 28, 19, 33];
            List<int> expected = [25, 30, 35, 28, 33];
            var actual = Solve(input, 25, 35);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to filter ages in range.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Filtered ages in range successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 7: Filtering Ages in a Range ===");
        Console.WriteLine($"Purpose: This exercise helps you practice combining two conditions inside a single Where() lambda using the logical && operator.");
        Console.WriteLine();
        List<int> sampleInput = [22, 25, 30, 35, 40, 28, 19, 33];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput, 25, 35);
            Console.WriteLine($"Ages in range [25, 35]: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
