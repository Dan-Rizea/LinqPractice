using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 37: Combining Lists Without Duplicates
/// 
/// Practice Problem: Combine two lists of student names into a single list, ensuring no duplicate names exist in the final result.
/// Purpose: This exercise helps you practice using Union() to merge two sequences while automatically removing duplicates.
/// Given Input: listA = "Alice", "Bob", "Charlie", listB = "Bob", "Dave", "Alice", "Eve"
/// Expected Output:
/// Combining two lists of names without duplicates:
/// Combined Names: Alice, Bob, Charlie, Dave, Eve
/// Union completed successfully.
/// </summary>
public class Exercise37 : LinqExerciseBase
{
    public override int Number => 37;
    public override string Title => "Combining Lists Without Duplicates";
    public override string Category => "Set Operations";
    public override string Problem => @"Combine two lists of student names into a single list, ensuring no duplicate names exist in the final result.";
    public override string Purpose => @"This exercise helps you practice using Union() to merge two sequences while automatically removing duplicates.";
    public override string GivenInput => @"listA = ""Alice"", ""Bob"", ""Charlie"", listB = ""Bob"", ""Dave"", ""Alice"", ""Eve""";
    public override string ExpectedOutput => @"Combining two lists of names without duplicates:
Combined Names: Alice, Bob, Charlie, Dave, Eve
Union completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Union(), passing the second list as an argument.",
        "Union() automatically removes duplicates while combining both sequences.",
        "Convert the result to a list with ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "listA.Union(listB): Combines both sequences into one, automatically removing any duplicate values that appear in either list.",
        "Result: Names like \"Bob\" and \"Alice\", which appear in both lists, are included only once in the final result.",
        "Order: Union() preserves the order elements were first encountered, scanning listA first and then listB for any new values.",
        ".ToList(): Converts the resulting sequence into a concrete List<string>."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class UnionDemo
    {
        static void Main(string[] args)
        {
            List<string> listA = new List<string> { ""Alice"", ""Bob"", ""Charlie"" };
            List<string> listB = new List<string> { ""Bob"", ""Dave"", ""Alice"", ""Eve"" };
            Console.WriteLine(""Combining two lists of names without duplicates:"");
            List<string> combinedNames = listA.Union(listB).ToList();
            Console.WriteLine($""Combined Names: {string.Join("", "", combinedNames)}"");
            Console.WriteLine(""Union completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 37: Combining Lists Without Duplicates
    /// </summary>
    public static List<string> Solve(List<string> listA, List<string> listB)
    {
            // TODO: Combine two lists of names without duplicates using Union.
            return listA.Union(listB).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> listA = ["Alice", "Bob", "Charlie"];
            List<string> listB = ["Bob", "Dave", "Alice", "Eve"];
            List<string> expected = ["Alice", "Bob", "Charlie", "Dave", "Eve"];
            var actual = Solve(listA, listB);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Union result mismatch.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Combined lists without duplicates successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 37: Combining Lists Without Duplicates ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Union() to merge two sequences while automatically removing duplicates.");
        Console.WriteLine();
        List<string> listA = ["Alice", "Bob", "Charlie"]; List<string> listB = ["Bob", "Dave", "Alice", "Eve"];
        var result = Solve(listA, listB);
            Console.WriteLine($"Combined Names: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
