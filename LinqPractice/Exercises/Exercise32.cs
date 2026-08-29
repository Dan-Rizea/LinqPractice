using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 32: Counting Words by Length
/// 
/// Practice Problem: Group a list of words by their length, and display the length along with the count of words that match that length.
/// Purpose: This exercise helps you practice combining GroupBy() with Count() to summarize how many items fall into each group.
/// Given Input: words = "cat", "dog", "fish", "bird", "ant", "lion", "owl", "bee"
/// Expected Output:
/// Grouping words by length and counting each group:
/// Length 3: 5 words
/// Length 4: 3 words
/// Counting completed successfully.
/// </summary>
public class Exercise32 : LinqExerciseBase
{
    public override int Number => 32;
    public override string Title => "Counting Words by Length";
    public override string Category => "Grouping";
    public override string Problem => @"Group a list of words by their length, and display the length along with the count of words that match that length.";
    public override string Purpose => @"This exercise helps you practice combining GroupBy() with Count() to summarize how many items fall into each group.";
    public override string GivenInput => @"words = ""cat"", ""dog"", ""fish"", ""bird"", ""ant"", ""lion"", ""owl"", ""bee""";
    public override string ExpectedOutput => @"Grouping words by length and counting each group:
Length 3: 5 words
Length 4: 3 words
Counting completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use GroupBy() with a lambda selecting each word's Length.",
        "For each group, call group.Count() to get how many words share that length.",
        "Project the results into an anonymous object containing the length and its count."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "words.GroupBy(w => w.Length): Groups the words based on their character count.",
        "group.Count(): Counts how many words fall into each individual group.",
        "new { Length = group.Key, Count = group.Count() }: Projects each group into an anonymous type pairing the length with how many words share that length."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class WordLengthCounter
    {
        static void Main(string[] args)
        {
            List<string> words = new List<string> { ""cat"", ""dog"", ""fish"", ""bird"", ""ant"", ""lion"", ""owl"", ""bee"" };
            Console.WriteLine(""Grouping words by length and counting each group:"");
            var groupedByLength = words
                .GroupBy(w => w.Length)
                .Select(group => new
                {
                    Length = group.Key,
                    Count = group.Count()
                });
            foreach (var entry in groupedByLength)
            {
                Console.WriteLine($""Length {entry.Length}: {entry.Count} words"");
            }
            Console.WriteLine(""Counting completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 32: Counting Words by Length
    /// </summary>
    public static Dictionary<int, int> Solve(List<string> words)
    {
            // TODO: Group words by their length and return a Dictionary of Length -> Word Count.
            return words.GroupBy(w => w.Length).ToDictionary(w => w.Key, w => w.Count());
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["cat", "dog", "fish", "bird", "ant", "lion", "owl", "bee"];
            Dictionary<int, int> expected = new() { { 3, 5 }, { 4, 3 } };
            var actual = Solve(input);
            if (!DictionariesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to count words by length.");
            return ExerciseTestResult.Success("Counted words by length correctly!");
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
        Console.WriteLine($"=== Exercise 32: Counting Words by Length ===");
        Console.WriteLine($"Purpose: This exercise helps you practice combining GroupBy() with Count() to summarize how many items fall into each group.");
        Console.WriteLine();
        List<string> sampleInput = ["cat", "dog", "fish", "bird", "ant", "lion", "owl", "bee"];
        var result = Solve(sampleInput);
            foreach (var kvp in result)
                Console.WriteLine($"Length {kvp.Key}: {kvp.Value} words");
        Console.WriteLine();
    }
}
