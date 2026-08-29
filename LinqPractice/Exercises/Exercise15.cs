using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 15: Finding Unique Characters
/// 
/// Practice Problem: Given a sentence, extract a list of all unique characters used, sorted alphabetically.
/// Purpose: This exercise helps you practice treating a string as a sequence of characters in LINQ, chaining Where(), Distinct(), and OrderBy() together.
/// Given Input: sentence = "the quick brown fox"
/// Expected Output:
/// Extracting unique characters from "the quick brown fox":
/// Unique Characters: b, c, e, f, h, i, k, n, o, q, r, t, u, w, x
/// Extraction completed successfully.
/// </summary>
public class Exercise15 : LinqExerciseBase
{
    public override int Number => 15;
    public override string Title => "Finding Unique Characters";
    public override string Category => "Set Operations";
    public override string Problem => @"Given a sentence, extract a list of all unique characters used, sorted alphabetically.";
    public override string Purpose => @"This exercise helps you practice treating a string as a sequence of characters in LINQ, chaining Where(), Distinct(), and OrderBy() together.";
    public override string GivenInput => @"sentence = ""the quick brown fox""";
    public override string ExpectedOutput => @"Extracting unique characters from ""the quick brown fox"":
Unique Characters: b, c, e, f, h, i, k, n, o, q, r, t, u, w, x
Extraction completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Remember that a string can be enumerated directly as a sequence of characters in LINQ.",
        "Use Where() to exclude spaces, then Distinct() to remove duplicate letters.",
        "Finish with OrderBy(c => c) to sort the remaining characters alphabetically."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "sentence.Where(c => c != ' '): Since a string can be treated as a sequence of characters, this filters out spaces before processing.",
        ".Distinct(): Removes any duplicate characters, keeping only the first occurrence of each.",
        ".OrderBy(c => c): Sorts the remaining unique characters into alphabetical order.",
        "Why chain them: These three operations together produce exactly the unique letters used in the sentence, sorted alphabetically."
    };

    public override string SolutionCode => @"using System;
using System.Linq;

namespace LinqUtilities
{
    class UniqueCharacterFinder
    {
        static void Main(string[] args)
        {
            string sentence = ""the quick brown fox"";

            Console.WriteLine($""Extracting unique characters from \""{sentence}\"":"");

            var uniqueChars = sentence
                .Where(c => c != ' ')
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            Console.WriteLine($""Unique Characters: {string.Join("", "", uniqueChars)}"");
            Console.WriteLine(""Extraction completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 15: Finding Unique Characters
    /// </summary>
    public static List<char> Solve(string sentence)
    {
        // TODO: Extract unique non-space characters from sentence and sort them alphabetically.
        return sentence.ToCharArray().Where(s => s != ' ').Distinct().Order().ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            string input = "the quick brown fox";
            List<char> expected = ['b', 'c', 'e', 'f', 'h', 'i', 'k', 'n', 'o', 'q', 'r', 't', 'u', 'w', 'x'];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to extract sorted unique characters.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Extracted unique characters successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 15: Finding Unique Characters ===");
        Console.WriteLine($"Purpose: This exercise helps you practice treating a string as a sequence of characters in LINQ, chaining Where(), Distinct(), and OrderBy() together.");
        Console.WriteLine();
        string sampleInput = "the quick brown fox";
        var result = Solve(sampleInput);
            Console.WriteLine($"Unique Characters: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
