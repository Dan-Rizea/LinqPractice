using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 24: Counting Matching Elements
/// 
/// Practice Problem: Count how many elements in a list of strings contain the word "LINQ".
/// Purpose: This exercise helps you practice using Count() with a predicate, which filters and counts in a single operation instead of chaining Where().Count().
/// Given Input: "I love LINQ", "This has nothing", "LINQ is powerful", "Another sentence", "LINQ makes life easier"
/// Expected Output:
/// Counting how many sentences mention "LINQ":
/// Count = 3
/// Counting completed successfully.
/// </summary>
public class Exercise24 : LinqExerciseBase
{
    public override int Number => 24;
    public override string Title => "Counting Matching Elements";
    public override string Category => "Aggregation";
    public override string Problem => @"Count how many elements in a list of strings contain the word ""LINQ"".";
    public override string Purpose => @"This exercise helps you practice using Count() with a predicate, which filters and counts in a single operation instead of chaining Where().Count().";
    public override string GivenInput => @"""I love LINQ"", ""This has nothing"", ""LINQ is powerful"", ""Another sentence"", ""LINQ makes life easier""";
    public override string ExpectedOutput => @"Counting how many sentences mention ""LINQ"":
Count = 3
Counting completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Count() with a lambda instead of Where().Count(), since it does both in one step.",
        "The condition should check s.Contains(\"LINQ\").",
        "Count() with a predicate returns the number of matching elements directly as an int."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "sentences.Count(s => s.Contains(\"LINQ\")): Counts how many elements in the list satisfy the given condition, without needing to first filter and then measure the length separately.",
        "s.Contains(\"LINQ\"): Checks whether each string includes the substring \"LINQ\" anywhere within it.",
        "Why this works: Count()'s selector overload combines filtering and counting into a single operation."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class ConditionCounter
    {
        static void Main(string[] args)
        {
            List<string> sentences = new List<string>
            {
                ""I love LINQ"",
                ""This has nothing"",
                ""LINQ is powerful"",
                ""Another sentence"",
                ""LINQ makes life easier""
            };
            Console.WriteLine(""Counting how many sentences mention \""LINQ\"":"");
            int count = sentences.Count(s => s.Contains(""LINQ""));
            Console.WriteLine($""Count = {count}"");
            Console.WriteLine(""Counting completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 24: Counting Matching Elements
    /// </summary>
    public static int Solve(List<string> sentences, string keyword = "LINQ")
    {
            // TODO: Count how many strings contain the given keyword.
            return sentences.Count(s => s.Contains(keyword));
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["I love LINQ", "This has nothing", "LINQ is powerful", "Another sentence", "LINQ makes life easier"];
            int expected = 3;
            var actual = Solve(input, "LINQ");
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Counted matching elements correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 24: Counting Matching Elements ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Count() with a predicate, which filters and counts in a single operation instead of chaining Where().Count().");
        Console.WriteLine();
        List<string> sampleInput = ["I love LINQ", "This has nothing", "LINQ is powerful", "Another sentence", "LINQ makes life easier"];
        var result = Solve(sampleInput, "LINQ");
            Console.WriteLine($"Count = {result}");
        Console.WriteLine();
    }
}
