using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 27: Summing Department Salaries
/// 
/// Practice Problem: Calculate the total monthly salary expense for a specific department from a list of Employee objects.
/// Purpose: This exercise helps you practice chaining Where() and Sum() together to total a property across only a filtered subset of a collection.
/// Given Input: Alice (Engineering, $8500), Bob (Sales, $6000), Charlie (Engineering, $9200), Dave (Marketing, $5500), Eve (Engineering, $7800)
/// Expected Output:
/// Calculating total monthly salary for the Engineering department:
/// Total Salary = $25500
/// Calculation completed successfully.
/// </summary>
public class Exercise27 : LinqExerciseBase
{
    public override int Number => 27;
    public override string Title => "Summing Department Salaries";
    public override string Category => "Aggregation";
    public override string Problem => @"Calculate the total monthly salary expense for a specific department from a list of Employee objects.";
    public override string Purpose => @"This exercise helps you practice chaining Where() and Sum() together to total a property across only a filtered subset of a collection.";
    public override string GivenInput => @"Alice (Engineering, $8500), Bob (Sales, $6000), Charlie (Engineering, $9200), Dave (Marketing, $5500), Eve (Engineering, $7800)";
    public override string ExpectedOutput => @"Calculating total monthly salary for the Engineering department:
Total Salary = $25500
Calculation completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Where() to filter employees down to the target department.",
        "Chain Sum() with a lambda selecting the Salary property: e => e.Salary.",
        "The result is the total salary expense for just that department."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "employees.Where(e => e.Department == \"Engineering\"): Filters the list down to only employees belonging to the target department.",
        ".Sum(e => e.Salary): Adds together the Salary property of every employee that passed the filter.",
        "Why chain them: Chaining Where() and Sum() together produces the total salary bill for just that one department, without affecting the original list."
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
    class SalaryBillCalculator
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee(""Alice"", ""Engineering"", 8500m),
                new Employee(""Bob"", ""Sales"", 6000m),
                new Employee(""Charlie"", ""Engineering"", 9200m),
                new Employee(""Dave"", ""Marketing"", 5500m),
                new Employee(""Eve"", ""Engineering"", 7800m)
            };
            Console.WriteLine(""Calculating total monthly salary for the Engineering department:"");
            decimal totalSalary = employees
                .Where(e => e.Department == ""Engineering"")
                .Sum(e => e.Salary);
            Console.WriteLine($""Total Salary = ${totalSalary}"");
            Console.WriteLine(""Calculation completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 27: Summing Department Salaries
    /// </summary>
    public static decimal Solve(List<Employee> employees, string department = "Engineering")
    {
        // TODO: Calculate total monthly salary for employees in the given department.
        return employees.Where(e => e.Department == department).Sum(e => e.Salary);
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<Employee> input = [
                new("Alice", "Engineering", 8500m),
                new("Bob", "Sales", 6000m),
                new("Charlie", "Engineering", 9200m),
                new("Dave", "Marketing", 5500m),
                new("Eve", "Engineering", 7800m)
            ];
            decimal expected = 25500m;
            var actual = Solve(input, "Engineering");
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Summed department salaries correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 27: Summing Department Salaries ===");
        Console.WriteLine($"Purpose: This exercise helps you practice chaining Where() and Sum() together to total a property across only a filtered subset of a collection.");
        Console.WriteLine();
        List<Employee> sampleInput = [
                new("Alice", "Engineering", 8500m),
                new("Bob", "Sales", 6000m),
                new("Charlie", "Engineering", 9200m),
                new("Dave", "Marketing", 5500m),
                new("Eve", "Engineering", 7800m)
            ];
        var result = Solve(sampleInput, "Engineering");
            Console.WriteLine($"Total Salary = ${result}");
        Console.WriteLine();
    }
}
