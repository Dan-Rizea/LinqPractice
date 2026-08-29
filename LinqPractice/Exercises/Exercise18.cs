using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 18: Extracting Unique Email Domains
/// 
/// Practice Problem: Given a list of email addresses, extract a unique list of email domains.
/// Purpose: This exercise helps you practice combining string parsing with Select() and Distinct() to extract and deduplicate a derived piece of data.
/// Given Input: emails = "alice@gmail.com", "bob@yahoo.com", "charlie@gmail.com", "dave@outlook.com", "eve@yahoo.com"
/// Expected Output:
/// Extracting unique email domains:
/// Domains: gmail.com, yahoo.com, outlook.com
/// Domain extraction completed successfully.
/// </summary>
public class Exercise18 : LinqExerciseBase
{
    public override int Number => 18;
    public override string Title => "Extracting Unique Email Domains";
    public override string Category => "Set Operations";
    public override string Problem => @"Given a list of email addresses, extract a unique list of email domains.";
    public override string Purpose => @"This exercise helps you practice combining string parsing with Select() and Distinct() to extract and deduplicate a derived piece of data.";
    public override string GivenInput => @"emails = ""alice@gmail.com"", ""bob@yahoo.com"", ""charlie@gmail.com"", ""dave@outlook.com"", ""eve@yahoo.com""";
    public override string ExpectedOutput => @"Extracting unique email domains:
Domains: gmail.com, yahoo.com, outlook.com
Domain extraction completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Select() with a lambda that splits each email on '@' and takes the second part: email.Split('@')[1].",
        "Chain Distinct() after Select() to remove duplicate domains.",
        "Convert the result to a list with ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "email.Split('@')[1]: Splits each email address on the '@' character and takes the second part, which is the domain.",
        ".Select(email => ...): Applies this splitting logic to every email address in the list, projecting each one down to just its domain.",
        ".Distinct(): Removes duplicate domains, since multiple emails often share the same provider.",
        "Result: The final list contains each domain exactly once, in the order it was first encountered."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class DomainExtractor
    {
        static void Main(string[] args)
        {
            List<string> emails = new List<string>
            {
                ""alice@gmail.com"",
                ""bob@yahoo.com"",
                ""charlie@gmail.com"",
                ""dave@outlook.com"",
                ""eve@yahoo.com""
            };
            Console.WriteLine(""Extracting unique email domains:"");
            List<string> domains = emails
                .Select(email => email.Split('@')[1])
                .Distinct()
                .ToList();
            Console.WriteLine($""Domains: {string.Join("", "", domains)}"");
            Console.WriteLine(""Domain extraction completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 18: Extracting Unique Email Domains
    /// </summary>
    public static List<string> Solve(List<string> emails)
    {
        // TODO: Extract unique domain names (part after '@') from the list of emails.
        return emails.Select(e => e.Split("@")[1]).Distinct().ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["alice@gmail.com", "bob@yahoo.com", "charlie@gmail.com", "dave@outlook.com", "eve@yahoo.com"];
            List<string> expected = ["gmail.com", "yahoo.com", "outlook.com"];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to extract unique email domains.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Extracted unique domains successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 18: Extracting Unique Email Domains ===");
        Console.WriteLine($"Purpose: This exercise helps you practice combining string parsing with Select() and Distinct() to extract and deduplicate a derived piece of data.");
        Console.WriteLine();
        List<string> sampleInput = ["alice@gmail.com", "bob@yahoo.com", "charlie@gmail.com", "dave@outlook.com", "eve@yahoo.com"];
        var result = Solve(sampleInput);
            Console.WriteLine($"Domains: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
