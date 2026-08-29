using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 31: Grouping People by Age
/// 
/// Practice Problem: Given a list of Person objects, group them by their Age.
/// Purpose: This exercise helps you practice the basics of GroupBy(), organizing a flat list of objects into groups that share a common property value.
/// Given Input: Alice (30), Bob (25), Charlie (30), Dave (25), Eve (35)
/// Expected Output:
/// Grouping people by age:
/// Age 30: Alice, Charlie
/// Age 25: Bob, Dave
/// Age 35: Eve
/// Grouping completed successfully.
/// </summary>
public class Exercise31 : LinqExerciseBase
{
    public override int Number => 31;
    public override string Title => "Grouping People by Age";
    public override string Category => "Grouping";
    public override string Problem => @"Given a list of Person objects, group them by their Age.";
    public override string Purpose => @"This exercise helps you practice the basics of GroupBy(), organizing a flat list of objects into groups that share a common property value.";
    public override string GivenInput => @"Alice (30), Bob (25), Charlie (30), Dave (25), Eve (35)";
    public override string ExpectedOutput => @"Grouping people by age:
Age 30: Alice, Charlie
Age 25: Bob, Dave
Age 35: Eve
Grouping completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use GroupBy() with a lambda selecting the Age property.",
        "Loop through the resulting groups; each one has a Key (the age) and a collection of matching people.",
        "Use group.Select() to pull out just the names within each group."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "people.GroupBy(p => p.Age): Organizes the list into groups, one for each distinct Age value found.",
        "group.Key: Within each group, this holds the Age value that all the people in that group share.",
        "group.Select(p => p.Name): Projects each group down to just the names of the people inside it.",
        "Order of groups: Groups appear in the order their key was first encountered while scanning the original list, not sorted numerically."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class Person
    {
        public string Name;
        public int Age;
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
    class AgeGrouper
    {
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>
            {
                new Person(""Alice"", 30),
                new Person(""Bob"", 25),
                new Person(""Charlie"", 30),
                new Person(""Dave"", 25),
                new Person(""Eve"", 35)
            };
            Console.WriteLine(""Grouping people by age:"");
            var groupedByAge = people.GroupBy(p => p.Age);
            foreach (var group in groupedByAge)
            {
                Console.WriteLine($""Age {group.Key}: {string.Join("", "", group.Select(p => p.Name))}"");
            }
            Console.WriteLine(""Grouping completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 31: Grouping People by Age
    /// </summary>
    public static Dictionary<int, List<string>> Solve(List<Person> people)
    {
            // TODO: Group people by their Age and return a Dictionary of Age -> List of Names.
            return people.GroupBy(p => p.Age).ToDictionary(p => p.Key, p => p.Select(p => p.Name).ToList());
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<Person> input = [
                new("Alice", 30),
                new("Bob", 25),
                new("Charlie", 30),
                new("Dave", 25),
                new("Eve", 35)
            ];
            var actual = Solve(input);
            if (actual == null || actual.Count != 3 ||
                !actual.ContainsKey(30) || !actual[30].SequenceEqual(["Alice", "Charlie"]) ||
                !actual.ContainsKey(25) || !actual[25].SequenceEqual(["Bob", "Dave"]) ||
                !actual.ContainsKey(35) || !actual[35].SequenceEqual(["Eve"]))
            {
                return ExerciseTestResult.Failure("Grouping by age did not match expected groups.");
            }
            return ExerciseTestResult.Success("Grouped people by age correctly!");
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
        Console.WriteLine($"=== Exercise 31: Grouping People by Age ===");
        Console.WriteLine($"Purpose: This exercise helps you practice the basics of GroupBy(), organizing a flat list of objects into groups that share a common property value.");
        Console.WriteLine();
        List<Person> sampleInput = [
                new("Alice", 30),
                new("Bob", 25),
                new("Charlie", 30),
                new("Dave", 25),
                new("Eve", 35)
            ];
        var result = Solve(sampleInput);
            foreach (var kvp in result)
                Console.WriteLine($"Age {kvp.Key}: {string.Join(", ", kvp.Value)}");
        Console.WriteLine();
    }
}
