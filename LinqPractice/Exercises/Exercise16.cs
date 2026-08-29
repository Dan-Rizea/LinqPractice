using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 16: Projecting with Index
/// 
/// Practice Problem: Given a list of strings, return a new string array where each item looks like "Index: {index}, Value: {value}".
/// Purpose: This exercise helps you practice using the overload of Select() that provides each element's position, useful when the index itself is part of the output.
/// Given Input: items = new List<string> { "Red", "Green", "Blue" }
/// Expected Output:
/// Projecting each item with its index:
/// Index: 0, Value: Red
/// Index: 1, Value: Green
/// Index: 2, Value: Blue
/// Index projection completed successfully.
/// </summary>
public class Exercise16 : LinqExerciseBase
{
    public override int Number => 16;
    public override string Title => "Projecting with Index";
    public override string Category => "Projection";
    public override string Problem => @"Given a list of strings, return a new string array where each item looks like ""Index: {index}, Value: {value}"".";
    public override string Purpose => @"This exercise helps you practice using the overload of Select() that provides each element's position, useful when the index itself is part of the output.";
    public override string GivenInput => @"items = new List<string> { ""Red"", ""Green"", ""Blue"" }";
    public override string ExpectedOutput => @"Projecting each item with its index:
Index: 0, Value: Red
Index: 1, Value: Green
Index: 2, Value: Blue
Index projection completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use the overload of Select() that takes a lambda with two parameters: (value, index).",
        "Build a formatted string inside the lambda using both parameters.",
        "Convert the result to an array with ToArray()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "items.Select((value, index) => ...): Uses the overload of Select() that provides both the element and its zero-based position in the sequence.",
        "(value, index) =>: The lambda takes two parameters instead of one, the item itself and its index.",
        "$\"Index: {index}, Value: {value}\": Combines both pieces of information into a single formatted string for each element.",
        ".ToArray(): Converts the projected sequence into a string array."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class IndexProjector
    {
        static void Main(string[] args)
        {
            List<string> items = new List<string> { ""Red"", ""Green"", ""Blue"" };
            Console.WriteLine(""Projecting each item with its index:"");
            string[] result = items
                .Select((value, index) => $""Index: {index}, Value: {value}"")
                .ToArray();
            foreach (string line in result)
            {
                Console.WriteLine(line);
            }
            Console.WriteLine(""Index projection completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 16: Projecting with Index
    /// </summary>
    public static List<string> Solve(List<string> items)
    {
            // TODO: Project each element into format 'Index: {index}, Value: {value}' using Select's index overload.
            return items.Select((item, index) => $"Index: {index}, Value: {item}").ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["Red", "Green", "Blue"];
            List<string> expected = ["Index: 0, Value: Red", "Index: 1, Value: Green", "Index: 2, Value: Blue"];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed index projection.", string.Join("; ", actual), string.Join("; ", expected));
            return ExerciseTestResult.Success("Projected with index successfully!", string.Join("; ", actual), string.Join("; ", expected));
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
        Console.WriteLine($"=== Exercise 16: Projecting with Index ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using the overload of Select() that provides each element's position, useful when the index itself is part of the output.");
        Console.WriteLine();
        List<string> sampleInput = ["Red", "Green", "Blue"];
        var result = Solve(sampleInput);
            foreach (var line in result) Console.WriteLine(line);
        Console.WriteLine();
    }
}
