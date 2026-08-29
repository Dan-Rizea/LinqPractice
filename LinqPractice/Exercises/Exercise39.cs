using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 39: Finding the Highest Paid Employee per Department
/// 
/// Practice Problem: Group a list of Employee objects by Department and find the highest-paid employee in each department.
/// Purpose: This exercise helps you practice combining GroupBy() with MaxBy() to find the top element within each individual group, rather than across the whole collection.
/// Given Input: Alice (Engineering, $8500), Bob (Sales, $6000), Charlie (Engineering, $9200), Dave (Sales, $7200), Eve (Marketing, $5500)
/// Expected Output:
/// Finding the highest-paid employee in each department:
/// Engineering: Charlie ($9200)
/// Sales: Dave ($7200)
/// Marketing: Eve ($5500)
/// Search completed successfully.
/// </summary>
public class Exercise39 : LinqExerciseBase
{
    public override int Number => 39;
    public override string Title => "Finding the Highest Paid Employee per Department";
    public override string Category => "Grouping";
    public override string Problem => @"Group a list of Employee objects by Department and find the highest-paid employee in each department.";
    public override string Purpose => @"This exercise helps you practice combining GroupBy() with MaxBy() to find the top element within each individual group, rather than across the whole collection.";
    public override string GivenInput => @"Alice (Engineering, $8500), Bob (Sales, $6000), Charlie (Engineering, $9200), Dave (Sales, $7200), Eve (Marketing, $5500)";
    public override string ExpectedOutput => @"Finding the highest-paid employee in each department:
Engineering: Charlie ($9200)
Sales: Dave ($7200)
Marketing: Eve ($5500)
Search completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use GroupBy() to group employees by their Department.",
        "Inside a Select(), call group.MaxBy(e => e.Salary) to find the top earner in each group.",
        "The result is one Employee per department, the highest-paid one in that group."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "employees.GroupBy(e => e.Department): Groups all employees by which department they belong to.",
        "group.MaxBy(e => e.Salary): Within each department's group, finds the single Employee object with the highest Salary.",
        ".Select(group => ...): Applies this max-finding logic to every department group, producing one result per department.",
        "Why MaxBy(): Because it returns the whole Employee object rather than just the salary value, both the employee's name and salary remain available afterward."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class Employee
    {
        public string Name;
        public string Department;
        public decimal Salary;
        public Employee(string name, string department, decimal salary)
        {
            Name = name;
            Department = department;
            Salary = salary;
        }
    }
    class HighestPaidFinder
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee(""Alice"", ""Engineering"", 8500m),
                new Employee(""Bob"", ""Sales"", 6000m),
                new Employee(""Charlie"", ""Engineering"", 9200m),
                new Employee(""Dave"", ""Sales"", 7200m),
                new Employee(""Eve"", ""Marketing"", 5500m)
            };
            Console.WriteLine(""Finding the highest-paid employee in each department:"");
            var highestPaidByDepartment = employees
                .GroupBy(e => e.Department)
                .Select(group => group.MaxBy(e => e.Salary));
            foreach (Employee employee in highestPaidByDepartment)
            {
                Console.WriteLine($""{employee.Department}: {employee.Name} (${employee.Salary})"");
            }
            Console.WriteLine(""Search completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 39: Finding the Highest Paid Employee per Department
    /// </summary>
    public static List<Employee> Solve(List<Employee> employees)
    {
            // TODO: Group employees by Department and find the highest-paid Employee in each group.
            return employees.GroupBy(e => e.Department).Select(e => e.MaxBy(e => e.Salary)).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<Employee> input = [
                new("Alice", "Engineering", 8500m),
                new("Bob", "Sales", 6000m),
                new("Charlie", "Engineering", 9200m),
                new("Dave", "Sales", 7200m),
                new("Eve", "Marketing", 5500m)
            ];
            List<Employee> expected = [
                new("Charlie", "Engineering", 9200m),
                new("Dave", "Sales", 7200m),
                new("Eve", "Marketing", 5500m)
            ];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Highest paid employee per department mismatch.", string.Join("; ", actual), string.Join("; ", expected));
            return ExerciseTestResult.Success("Found highest paid employee per department!", string.Join("; ", actual), string.Join("; ", expected));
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
        Console.WriteLine($"=== Exercise 39: Finding the Highest Paid Employee per Department ===");
        Console.WriteLine($"Purpose: This exercise helps you practice combining GroupBy() with MaxBy() to find the top element within each individual group, rather than across the whole collection.");
        Console.WriteLine();
        List<Employee> sampleInput = [
                new("Alice", "Engineering", 8500m),
                new("Bob", "Sales", 6000m),
                new("Charlie", "Engineering", 9200m),
                new("Dave", "Sales", 7200m),
                new("Eve", "Marketing", 5500m)
            ];
        var result = Solve(sampleInput);
            foreach (var emp in result)
                Console.WriteLine($"{emp.Department}: {emp.Name} (${emp.Salary})");
        Console.WriteLine();
    }
}
