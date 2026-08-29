using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 17: Zipping Two Arrays Together
/// 
/// Practice Problem: Use Zip to combine an array of first names and an array of last names into a single "First Last" string array.
/// Purpose: This exercise helps you practice using Zip() to pair up elements from two sequences by their position and combine them into a single result.
/// Given Input: firstNames = "John", "Jane", "Jim", lastNames = "Doe", "Smith", "Brown"
/// Expected Output:
/// Combining first and last names using Zip:
/// Full Names: John Doe, Jane Smith, Jim Brown
/// Zipping completed successfully.
/// </summary>
public class Exercise17 : LinqExerciseBase
{
    public override int Number => 17;
    public override string Title => "Zipping Two Arrays Together";
    public override string Category => "Projection";
    public override string Problem => @"Use Zip to combine an array of first names and an array of last names into a single ""First Last"" string array.";
    public override string Purpose => @"This exercise helps you practice using Zip() to pair up elements from two sequences by their position and combine them into a single result.";
    public override string GivenInput => @"firstNames = ""John"", ""Jane"", ""Jim"", lastNames = ""Doe"", ""Smith"", ""Brown""";
    public override string ExpectedOutput => @"Combining first and last names using Zip:
Full Names: John Doe, Jane Smith, Jim Brown
Zipping completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Zip() to combine two sequences element by element based on their position.",
        "Pass the second array and a lambda that combines each pair: (first, last) => $\"{first} {last}\".",
        "The result pairs up elements at matching positions from both arrays."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "firstNames.Zip(lastNames, (first, last) => ...): Pairs up elements from two sequences by their position, combining the first element of each, then the second element of each, and so on.",
        "(first, last) => $\"{first} {last}\": The lambda defines how each paired-up pair of elements should be combined into a single result.",
        "Mismatched lengths: If the two arrays had different lengths, Zip() would only produce as many pairs as the shorter sequence has elements.",
        ".ToArray(): Converts the resulting sequence of combined names into a string array."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class NameZipper
    {
        static void Main(string[] args)
        {
            string[] firstNames = { ""John"", ""Jane"", ""Jim"" };
            string[] lastNames = { ""Doe"", ""Smith"", ""Brown"" };

            Console.WriteLine(""Combining first and last names using Zip:"");

            string[] fullNames = firstNames
                .Zip(lastNames, (first, last) => $""{first} {last}"")
                .ToArray();

            Console.WriteLine($""Full Names: {string.Join("", "", fullNames)}"");
            Console.WriteLine(""Zipping completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 17: Zipping Two Arrays Together
    /// </summary>
    public static string[] Solve(string[] firstNames, string[] lastNames)
    {
            // TODO: Combine first and last names pairwise using Zip.
            return firstNames.Zip(lastNames, (fn, ln) => fn + " " + ln).ToArray();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            string[] firsts = ["John", "Jane", "Jim"];
            string[] lasts = ["Doe", "Smith", "Brown"];
            string[] expected = ["John Doe", "Jane Smith", "Jim Brown"];
            var actual = Solve(firsts, lasts);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to zip name arrays.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Zipped arrays successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 17: Zipping Two Arrays Together ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Zip() to pair up elements from two sequences by their position and combine them into a single result.");
        Console.WriteLine();
        string[] firstNames = ["John", "Jane", "Jim"]; string[] lastNames = ["Doe", "Smith", "Brown"];
        var result = Solve(firstNames, lastNames);
            Console.WriteLine($"Full Names: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
