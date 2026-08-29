using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 2: Finding Long Words
/// 
/// Practice Problem: Given a list of words, find all words that have more than 5 characters.
/// Purpose: This exercise helps you practice filtering a sequence of strings based on a property of each element, in this case, its length.
/// Given Input: words = new List<string> { "cat", "elephant", "dog", "butterfly", "ox", "giraffe" }
/// Expected Output:
/// Finding words longer than 5 characters:
/// Long Words: elephant, butterfly, giraffe
/// Filtering completed successfully.
/// </summary>
public class Exercise02 : LinqExerciseBase
{
    public override int Number => 2;
    public override string Title => "Finding Long Words";
    public override string Category => "Filtering";
    public override string Problem => @"Given a list of words, find all words that have more than 5 characters.";
    public override string Purpose => @"This exercise helps you practice filtering a sequence of strings based on a property of each element, in this case, its length.";
    public override string GivenInput => @"words = new List<string> { ""cat"", ""elephant"", ""dog"", ""butterfly"", ""ox"", ""giraffe"" }";
    public override string ExpectedOutput => @"Finding words longer than 5 characters:
Long Words: elephant, butterfly, giraffe
Filtering completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Where() with a lambda that checks each word’s Length property.",
        "The condition should be w.Length > 5.",
        "Convert the result to a list with ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "words.Where(w => w.Length > 5): Filters the list to keep only words whose Length property is greater than 5.",
        "w.Length: Accesses each string’s character count directly within the lambda.",
        ".ToList(): Materializes the filtered results into a List<string>."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqUtilities
{
    class LongWordFinder
    {
        static void Main(string[] args)
        {
            List<string> words = new List<string> { ""cat"", ""elephant"", ""dog"", ""butterfly"", ""ox"", ""giraffe"" };

            Console.WriteLine(""Finding words longer than 5 characters:"");

            List<string> longWords = words.Where(w => w.Length > 5).ToList();

            Console.WriteLine($""Long Words: {string.Join("", "", longWords)}"");
            Console.WriteLine(""Filtering completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 2: Finding Long Words
    /// </summary>
    public static List<string> Solve(List<string> words, int minLength = 5)
    {
            // TODO: Return words with length strictly greater than minLength using LINQ.
            return words.Where(w => w.Length > minLength).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["cat", "elephant", "dog", "butterfly", "ox", "giraffe"];
            List<string> expected = ["elephant", "butterfly", "giraffe"];
            var actual = Solve(input, 5);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to find words longer than 5 chars.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Filtered long words correctly!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 2: Finding Long Words ===");
        Console.WriteLine($"Purpose: This exercise helps you practice filtering a sequence of strings based on a property of each element, in this case, its length.");
        Console.WriteLine();
        List<string> sampleInput = ["cat", "elephant", "dog", "butterfly", "ox", "giraffe"];
        Console.WriteLine($"Input: {string.Join(", ", sampleInput)}");
            var result = Solve(sampleInput, 5);
            Console.WriteLine($"Words > 5 chars: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
