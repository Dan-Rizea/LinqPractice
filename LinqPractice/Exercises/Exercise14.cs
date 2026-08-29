using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 14: Flattening Nested Lists
/// 
/// Practice Problem: Given a list of Department objects, where each department has a List<Employee>, flatten this into a single IEnumerable<Employee>.
/// Purpose: This exercise helps you practice using SelectMany() to flatten a collection of collections into one single sequence, rather than a sequence of lists.
/// Given Input: Engineering (Alice, Bob), Sales (Charlie), Marketing (Dave, Eve)
/// Expected Output:
/// Flattening all employees across every department:
/// All Employees: Alice, Bob, Charlie, Dave, Eve
/// Flattening completed successfully.
/// </summary>
public class Exercise14 : LinqExerciseBase
{
    public override int Number => 14;
    public override string Title => "Flattening Nested Lists";
    public override string Category => "Projection";
    public override string Problem => @"Given a list of Department objects, where each department has a List<Employee>, flatten this into a single IEnumerable<Employee>.";
    public override string Purpose => @"This exercise helps you practice using SelectMany() to flatten a collection of collections into one single sequence, rather than a sequence of lists.";
    public override string GivenInput => @"Engineering (Alice, Bob), Sales (Charlie), Marketing (Dave, Eve)";
    public override string ExpectedOutput => @"Flattening all employees across every department:
All Employees: Alice, Bob, Charlie, Dave, Eve
Flattening completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use SelectMany() instead of Select() to flatten a collection of collections.",
        "The lambda should return each department's Employees list: d => d.Employees.",
        "The result is a single flat IEnumerable<Employee>, not a list of lists."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "departments.SelectMany(d => d.Employees): Instead of returning a list of lists, SelectMany() combines every department's Employees collection into a single, flat sequence.",
        "d.Employees: For each department, this selects its nested list of employees, which SelectMany() then flattens automatically.",
        "IEnumerable<Employee> allEmployees: The result type is a single flat sequence of Employee objects, regardless of how many departments or employees per department existed.",
        "Why not Select(): Using Select() instead of SelectMany() here would have produced a sequence of lists instead of a single flattened sequence."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class Employee
    {
        public string Name;
        public Employee(string name)
        {
            Name = name;
        }
    }
    class Department
    {
        public string Name;
        public List<Employee> Employees;
        public Department(string name, List<Employee> employees)
        {
            Name = name;
            Employees = employees;
        }
    }
    class DepartmentFlattener
    {
        static void Main(string[] args)
        {
            List<Department> departments = new List<Department>
            {
                new Department(""Engineering"", new List<Employee> { new Employee(""Alice""), new Employee(""Bob"") }),
                new Department(""Sales"", new List<Employee> { new Employee(""Charlie"") }),
                new Department(""Marketing"", new List<Employee> { new Employee(""Dave""), new Employee(""Eve"") })
            };
            Console.WriteLine(""Flattening all employees across every department:"");
            IEnumerable<Employee> allEmployees = departments.SelectMany(d => d.Employees);
            Console.WriteLine($""All Employees: {string.Join("", "", allEmployees.Select(e => e.Name))}"");
            Console.WriteLine(""Flattening completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 14: Flattening Nested Lists
    /// </summary>
    public static List<string> Solve(List<DepartmentWithEmployees> departments)
    {
            // TODO: Flatten the nested department employee lists and extract all employee names using SelectMany.
            return departments.SelectMany(d => d.Employees).Select(e => e.Name).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<DepartmentWithEmployees> input = [
                new("Engineering", [new("Alice", "Engineering", 0), new("Bob", "Engineering", 0)]),
                new("Sales", [new("Charlie", "Sales", 0)]),
                new("Marketing", [new("Dave", "Marketing", 0), new("Eve", "Marketing", 0)])
            ];
            List<string> expected = ["Alice", "Bob", "Charlie", "Dave", "Eve"];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to flatten employee names.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Flattened nested lists successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 14: Flattening Nested Lists ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using SelectMany() to flatten a collection of collections into one single sequence, rather than a sequence of lists.");
        Console.WriteLine();
        List<DepartmentWithEmployees> sampleInput = [
                new("Engineering", [new("Alice", "Engineering", 0), new("Bob", "Engineering", 0)]),
                new("Sales", [new("Charlie", "Sales", 0)]),
                new("Marketing", [new("Dave", "Marketing", 0), new("Eve", "Marketing", 0)])
            ];
        var result = Solve(sampleInput);
            Console.WriteLine($"All Employees: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
