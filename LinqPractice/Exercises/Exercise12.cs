using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 12: Projecting Object Properties
/// 
/// Practice Problem: Given a list of User objects (with Id, Name, Email), project a new list containing only the Email strings.
/// Purpose: This exercise helps you practice using Select() to pull a single property out of a list of custom objects, producing a simpler, more focused collection.
/// Given Input: Users Alice, Bob, and Charlie, each with an Id, Name, and Email
/// Expected Output:
/// Extracting email addresses from user objects:
/// Emails: alice@example.com, bob@example.com, charlie@example.com
/// Projection completed successfully.
/// </summary>
public class Exercise12 : LinqExerciseBase
{
    public override int Number => 12;
    public override string Title => "Projecting Object Properties";
    public override string Category => "Projection";
    public override string Problem => @"Given a list of User objects (with Id, Name, Email), project a new list containing only the Email strings.";
    public override string Purpose => @"This exercise helps you practice using Select() to pull a single property out of a list of custom objects, producing a simpler, more focused collection.";
    public override string GivenInput => @"Users Alice, Bob, and Charlie, each with an Id, Name, and Email";
    public override string ExpectedOutput => @"Extracting email addresses from user objects:
Emails: alice@example.com, bob@example.com, charlie@example.com
Projection completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Select() with a lambda that accesses only the Email property.",
        "The lambda should be u => u.Email.",
        "Convert the projected sequence to a list with ToList()."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "users.Select(u => u.Email): Projects each User object down to just its Email property, discarding the Id and Name.",
        "u.Email: Accesses a single property of each object within the lambda.",
        "Result: A new List<string>, entirely separate from the original list of User objects."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class User
    {
        public int Id;
        public string Name;
        public string Email;
        public User(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }
    }
    class EmailProjector
    {
        static void Main(string[] args)
        {
            List<User> users = new List<User>
            {
                new User(1, ""Alice"", ""alice@example.com""),
                new User(2, ""Bob"", ""bob@example.com""),
                new User(3, ""Charlie"", ""charlie@example.com"")
            };
            Console.WriteLine(""Extracting email addresses from user objects:"");
            List<string> emails = users.Select(u => u.Email).ToList();
            Console.WriteLine($""Emails: {string.Join("", "", emails)}"");
            Console.WriteLine(""Projection completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 12: Projecting Object Properties
    /// </summary>
    public static List<string> Solve(List<User> users)
    {
        // TODO: Extract just the email addresses from the list of User objects.
        return users.Where(u => u.Email.EndsWith("@example.com")).Select(u => u.Email).ToList();    
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<User> input = [
                new(1, "Alice", "alice@example.com"),
                new(2, "Bob", "bob@example.com"),
                new(3, "Charlie", "charlie@example.com")
            ];
            List<string> expected = ["alice@example.com", "bob@example.com", "charlie@example.com"];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to project user emails.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Projected user emails successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 12: Projecting Object Properties ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Select() to pull a single property out of a list of custom objects, producing a simpler, more focused collection.");
        Console.WriteLine();
        List<User> sampleInput = [
                new(1, "Alice", "alice@example.com"),
                new(2, "Bob", "bob@example.com"),
                new(3, "Charlie", "charlie@example.com")
            ];
        var result = Solve(sampleInput);
            Console.WriteLine($"Emails: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
