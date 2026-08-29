using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 36: Finding Missing Products
/// 
/// Practice Problem: Find all products in Inventory List A that are completely missing from Inventory List B.
/// Purpose: This exercise helps you practice using Except() to find elements that exist in one sequence but not another.
/// Given Input: inventoryA = "Apple", "Banana", "Cherry", "Date", "Elderberry", inventoryB = "Banana", "Date", "Fig"
/// Expected Output:
/// Finding products in Inventory A that are missing from Inventory B:
/// Missing Products: Apple, Cherry, Elderberry
/// Difference calculation completed successfully.
/// </summary>
public class Exercise36 : LinqExerciseBase
{
    public override int Number => 36;
    public override string Title => "Finding Missing Products";
    public override string Category => "Set Operations";
    public override string Problem => @"Find all products in Inventory List A that are completely missing from Inventory List B.";
    public override string Purpose => @"This exercise helps you practice using Except() to find elements that exist in one sequence but not another.";
    public override string GivenInput => @"inventoryA = ""Apple"", ""Banana"", ""Cherry"", ""Date"", ""Elderberry"", inventoryB = ""Banana"", ""Date"", ""Fig""";
    public override string ExpectedOutput => @"Finding products in Inventory A that are missing from Inventory B:
Missing Products: Apple, Cherry, Elderberry
Difference calculation completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Except(), passing the second list as an argument.",
        "The result contains only elements from the first list that are not present in the second.",
        "Convert the result to a list with ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "inventoryA.Except(inventoryB): Returns every element from inventoryA that does not appear anywhere in inventoryB.",
        "Result: Elements that exist in both lists, like \"Banana\" and \"Date\", are removed from the result entirely.",
        ".ToList(): Converts the resulting sequence into a concrete List<string>."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class ExceptDemo
    {
        static void Main(string[] args)
        {
            List<string> inventoryA = new List<string> { ""Apple"", ""Banana"", ""Cherry"", ""Date"", ""Elderberry"" };
            List<string> inventoryB = new List<string> { ""Banana"", ""Date"", ""Fig"" };
            Console.WriteLine(""Finding products in Inventory A that are missing from Inventory B:"");
            List<string> missingProducts = inventoryA.Except(inventoryB).ToList();
            Console.WriteLine($""Missing Products: {string.Join("", "", missingProducts)}"");
            Console.WriteLine(""Difference calculation completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 36: Finding Missing Products
    /// </summary>
    public static List<string> Solve(List<string> inventoryA, List<string> inventoryB)
    {
            // TODO: Find products present in inventoryA that are missing from inventoryB using Except.
            return inventoryA.Except(inventoryB).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> inventoryA = ["Apple", "Banana", "Cherry", "Date", "Elderberry"];
            List<string> inventoryB = ["Banana", "Date", "Fig"];
            List<string> expected = ["Apple", "Cherry", "Elderberry"];
            var actual = Solve(inventoryA, inventoryB);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Except difference mismatch.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Found missing products successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 36: Finding Missing Products ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Except() to find elements that exist in one sequence but not another.");
        Console.WriteLine();
        List<string> inventoryA = ["Apple", "Banana", "Cherry", "Date", "Elderberry"]; List<string> inventoryB = ["Banana", "Date", "Fig"];
        var result = Solve(inventoryA, inventoryB);
            Console.WriteLine($"Missing Products: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
