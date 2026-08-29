using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 3: Sorting Names in Reverse
/// 
/// Practice Problem: Given a list of names, sort them in descending alphabetical order.
/// Purpose: This exercise helps you practice the OrderByDescending() method for sorting a sequence in reverse order using the elements’ natural comparison.
/// Given Input: names = new List<string> { "Charlie", "Alice", "Bob", "Eve", "Dave" }
/// Expected Output:
/// Sorting names in descending alphabetical order:
/// Sorted Names: Eve, Dave, Charlie, Bob, Alice
/// Sorting completed successfully.
/// </summary>
public class Exercise03 : LinqExerciseBase
{
    public override int Number => 3;
    public override string Title => "Sorting Names in Reverse";
    public override string Category => "Sorting";
    public override string Problem => @"Given a list of names, sort them in descending alphabetical order.";
    public override string Purpose => @"This exercise helps you practice the OrderByDescending() method for sorting a sequence in reverse order using the elements’ natural comparison.";
    public override string GivenInput => @"names = new List<string> { ""Charlie"", ""Alice"", ""Bob"", ""Eve"", ""Dave"" }";
    public override string ExpectedOutput => @"Sorting names in descending alphabetical order:
Sorted Names: Eve, Dave, Charlie, Bob, Alice
Sorting completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use OrderByDescending() instead of OrderBy() to sort in reverse order.",
        "Since you’re sorting the strings themselves, the lambda can simply be name => name.",
        "Call ToList() to get the final sorted list."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "names.OrderByDescending(name => name): Sorts the strings using their natural alphabetical comparison, but in reverse (Z to A) order.",
        "The lambda name => name: Tells LINQ to use each string’s own value as the sort key, rather than some derived property.",
        ".ToList(): Converts the sorted sequence into a concrete list."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class DescendingNameSorter
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string> { ""Charlie"", ""Alice"", ""Bob"", ""Eve"", ""Dave"" };
            Console.WriteLine(""Sorting names in descending alphabetical order:"");
            List<string> sortedNames = names.OrderByDescending(name => name).ToList();
            Console.WriteLine($""Sorted Names: {string.Join("", "", sortedNames)}"");
            Console.WriteLine(""Sorting completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 3: Sorting Names in Reverse
    /// </summary>
    public static List<string> Solve(List<string> names)
    {
            // TODO: Sort names in descending alphabetical order (Z to A) using LINQ.
            return names.OrderByDescending(n => n).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["Charlie", "Alice", "Bob", "Eve", "Dave"];
            List<string> expected = ["Eve", "Dave", "Charlie", "Bob", "Alice"];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to sort names in descending order.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Sorted names descending successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 3: Sorting Names in Reverse ===");
        Console.WriteLine($"Purpose: This exercise helps you practice the OrderByDescending() method for sorting a sequence in reverse order using the elements’ natural comparison.");
        Console.WriteLine();
        List<string> sampleInput = ["Charlie", "Alice", "Bob", "Eve", "Dave"];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput);
            Console.WriteLine($"Sorted Descending: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
