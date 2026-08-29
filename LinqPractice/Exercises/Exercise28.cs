using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 28: Counting Vowels with LINQ
/// 
/// Practice Problem: Given a string, count how many vowels (a, e, i, o, u) it contains using LINQ.
/// Purpose: This exercise helps you practice treating a string as a character sequence and using Count() with a predicate that checks membership in a small reference set.
/// Given Input: text = "Programming in LINQ is enjoyable"
/// Expected Output:
/// Counting vowels in "Programming in LINQ is enjoyable":
/// Vowel Count = 10
/// Counting completed successfully.
/// </summary>
public class Exercise28 : LinqExerciseBase
{
    public override int Number => 28;
    public override string Title => "Counting Vowels with LINQ";
    public override string Category => "Aggregation";
    public override string Problem => @"Given a string, count how many vowels (a, e, i, o, u) it contains using LINQ.";
    public override string Purpose => @"This exercise helps you practice treating a string as a character sequence and using Count() with a predicate that checks membership in a small reference set.";
    public override string GivenInput => @"text = ""Programming in LINQ is enjoyable""";
    public override string ExpectedOutput => @"Counting vowels in ""Programming in LINQ is enjoyable"":
Vowel Count = 10
Counting completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Convert the string to lowercase first with ToLower().",
        "Use Count() with a lambda that checks \"aeiou\".Contains(c) for each character.",
        "A string can be enumerated character by character, so LINQ methods like Count() work on it directly."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "text.ToLower(): Converts the string to lowercase first, so vowel comparisons only need to check one case.",
        ".Count(c => \"aeiou\".Contains(c)): Counts how many characters in the string are found within the \"aeiou\" reference string.",
        "\"aeiou\".Contains(c): Checks each character in text against the five vowels in a single, compact condition.",
        "Why this works: Treating the string as a sequence of characters lets Count() work directly on it, just like it would on any other LINQ sequence."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class VowelCounter
    {
        static void Main(string[] args)
        {
            string text = ""Programming in LINQ is enjoyable"";

            Console.WriteLine($""Counting vowels in \""{text}\"":"");

            int vowelCount = text.ToLower().Count(c => ""aeiou"".Contains(c));

            Console.WriteLine($""Vowel Count = {vowelCount}"");
            Console.WriteLine(""Counting completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 28: Counting Vowels with LINQ
    /// </summary>
    public static int Solve(string text)
    {
            // TODO: Count the number of vowels (a, e, i, o, u - case insensitive) using LINQ.
            var vowels = new List<char> {'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U'};
            return text.Count(t => vowels.Contains(t));
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            string input = "Programming in LINQ is enjoyable";
            int expected = 10;
            var actual = Solve(input);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Counted vowels correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 28: Counting Vowels with LINQ ===");
        Console.WriteLine($"Purpose: This exercise helps you practice treating a string as a character sequence and using Count() with a predicate that checks membership in a small reference set.");
        Console.WriteLine();
        string sampleInput = "Programming in LINQ is enjoyable";
        var result = Solve(sampleInput);
            Console.WriteLine($"Vowel Count = {result}");
        Console.WriteLine();
    }
}
