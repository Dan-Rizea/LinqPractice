using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 35: Finding Common Numbers
/// 
/// Practice Problem: Find the numbers that are present in both List A and List B.
/// Purpose: This exercise helps you practice using Intersect() to find elements shared by two sequences in a single method call.
/// Given Input: listA = { 1, 2, 3, 4, 5, 6 }, listB = { 4, 5, 6, 7, 8, 9 }
/// Expected Output:
/// Finding numbers present in both lists:
/// Common Numbers: 4, 5, 6
/// Intersection completed successfully.
/// </summary>
public class Exercise35 : LinqExerciseBase
{
    public override int Number => 35;
    public override string Title => "Finding Common Numbers";
    public override string Category => "Set Operations";
    public override string Problem => @"Find the numbers that are present in both List A and List B.";
    public override string Purpose => @"This exercise helps you practice using Intersect() to find elements shared by two sequences in a single method call.";
    public override string GivenInput => @"listA = { 1, 2, 3, 4, 5, 6 }, listB = { 4, 5, 6, 7, 8, 9 }";
    public override string ExpectedOutput => @"Finding numbers present in both lists:
Common Numbers: 4, 5, 6
Intersection completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Intersect(), passing the second list as an argument.",
        "The result contains only elements that exist in both sequences.",
        "Convert the result to a list with ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "listA.Intersect(listB): Returns only the elements that appear in both listA and listB, using each element's default equality comparison.",
        "Result: Contains each common value exactly once, even if it appeared multiple times in either original list.",
        ".ToList(): Converts the resulting sequence into a concrete List<int>."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class IntersectionDemo
    {
        static void Main(string[] args)
        {
            List<int> listA = new List<int> { 1, 2, 3, 4, 5, 6 };
            List<int> listB = new List<int> { 4, 5, 6, 7, 8, 9 };
            Console.WriteLine(""Finding numbers present in both lists:"");
            List<int> common = listA.Intersect(listB).ToList();
            Console.WriteLine($""Common Numbers: {string.Join("", "", common)}"");
            Console.WriteLine(""Intersection completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 35: Finding Common Numbers
    /// </summary>
    public static List<int> Solve(List<int> listA, List<int> listB)
    {
            // TODO: Find the intersection (numbers present in both lists) using Intersect.
            return listA.Intersect(listB).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<int> listA = [1, 2, 3, 4, 5, 6];
            List<int> listB = [4, 5, 6, 7, 8, 9];
            List<int> expected = [4, 5, 6];
            var actual = Solve(listA, listB);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Intersection result mismatch.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Found common numbers successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 35: Finding Common Numbers ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Intersect() to find elements shared by two sequences in a single method call.");
        Console.WriteLine();
        List<int> listA = [1, 2, 3, 4, 5, 6]; List<int> listB = [4, 5, 6, 7, 8, 9];
        var result = Solve(listA, listB);
            Console.WriteLine($"Common Numbers: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
