using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 34: Left Joining Employees and Departments
/// 
/// Practice Problem: Perform a left outer join between Employees and Departments so that employees without a department are still listed.
/// Purpose: This exercise helps you practice simulating a left outer join in LINQ using GroupJoin() combined with SelectMany() and DefaultIfEmpty(), since LINQ has no direct left-join method.
/// Given Input: Employees: Alice (Dept 10), Bob (Dept 20), Charlie (Dept 0, no matching department). Departments: 10 (Engineering), 20 (Sales)
/// Expected Output:
/// Performing a left outer join between employees and departments:
/// Alice: Engineering
/// Bob: Sales
/// Charlie: No Department
/// Left outer join completed successfully.
/// </summary>
public class Exercise34 : LinqExerciseBase
{
    public override int Number => 34;
    public override string Title => "Left Joining Employees and Departments";
    public override string Category => "Joining";
    public override string Problem => @"Perform a left outer join between Employees and Departments so that employees without a department are still listed.";
    public override string Purpose => @"This exercise helps you practice simulating a left outer join in LINQ using GroupJoin() combined with SelectMany() and DefaultIfEmpty(), since LINQ has no direct left-join method.";
    public override string GivenInput => @"Employees: Alice (Dept 10), Bob (Dept 20), Charlie (Dept 0, no matching department). Departments: 10 (Engineering), 20 (Sales)";
    public override string ExpectedOutput => @"Performing a left outer join between employees and departments:
Alice: Engineering
Bob: Sales
Charlie: No Department
Left outer join completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use GroupJoin() instead of Join(), so employees without a match still produce a group (an empty one).",
        "Chain SelectMany() with DefaultIfEmpty() on each employee's matched departments to flatten the groups while keeping unmatched employees.",
        "Use the null-conditional operator (department?.DepartmentName) combined with ?? to supply a fallback label for unmatched employees."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "employees.GroupJoin(departments, ...): Groups each employee with all matching departments (zero or more), unlike Join(), which drops employees with no match at all.",
        ".SelectMany(x => x.MatchedDepartments.DefaultIfEmpty(), ...): Flattens each employee's group of matches, and DefaultIfEmpty() inserts a single null placeholder if an employee had no matching department.",
        "department?.DepartmentName ?? \"No Department\": Uses the null-conditional and null-coalescing operators together to safely fall back to a default label when there is no matching department.",
        "Result: Because Charlie's DepartmentId of 0 doesn't match any real department's Id, he still appears in the result with \"No Department\" instead of being dropped entirely."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class Employee
    {
        public int Id;
        public string Name;
        public int DepartmentId;
        public Employee(int id, string name, int departmentId)
        {
            Id = id;
            Name = name;
            DepartmentId = departmentId;
        }
    }
    class Department
    {
        public int Id;
        public string DepartmentName;
        public Department(int id, string departmentName)
        {
            Id = id;
            DepartmentName = departmentName;
        }
    }
    class LeftOuterJoinDemo
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee(1, ""Alice"", 10),
                new Employee(2, ""Bob"", 20),
                new Employee(3, ""Charlie"", 0)
            };
            List<Department> departments = new List<Department>
            {
                new Department(10, ""Engineering""),
                new Department(20, ""Sales"")
            };
            Console.WriteLine(""Performing a left outer join between employees and departments:"");
            var employeeDepartments = employees
                .GroupJoin(
                    departments,
                    employee => employee.DepartmentId,
                    department => department.Id,
                    (employee, matchedDepartments) => new { employee.Name, MatchedDepartments = matchedDepartments }
                )
                .SelectMany(
                    x => x.MatchedDepartments.DefaultIfEmpty(),
                    (x, department) => new { x.Name, DepartmentName = department?.DepartmentName ?? ""No Department"" }
                );
            foreach (var entry in employeeDepartments)
            {
                Console.WriteLine($""{entry.Name}: {entry.DepartmentName}"");
            }
            Console.WriteLine(""Left outer join completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 34: Left Joining Employees and Departments
    /// </summary>
    public static List<EmployeeDeptInfo> Solve(List<EmployeeWithDeptId> employees, List<DepartmentWithId> departments)
    {
        // TODO: Perform a left outer join between employees and departments (default to "No Department").
        return employees.LeftJoin(departments,
            employee => employee.DepartmentId,
            department => department.Id,
            (employee, department) => new EmployeeDeptInfo(employee.Name, department?.DepartmentName ?? "No Department")
        ).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<EmployeeWithDeptId> employees = [ new(1, "Alice", 10), new(2, "Bob", 20), new(3, "Charlie", 0) ];
            List<DepartmentWithId> departments = [ new(10, "Engineering"), new(20, "Sales") ];
            List<EmployeeDeptInfo> expected = [
                new("Alice", "Engineering"),
                new("Bob", "Sales"),
                new("Charlie", "No Department")
            ];
            var actual = Solve(employees, departments);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Left outer join result mismatch.", string.Join("; ", actual), string.Join("; ", expected));
            return ExerciseTestResult.Success("Performed left outer join successfully!", string.Join("; ", actual), string.Join("; ", expected));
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
        Console.WriteLine($"=== Exercise 34: Left Joining Employees and Departments ===");
        Console.WriteLine($"Purpose: This exercise helps you practice simulating a left outer join in LINQ using GroupJoin() combined with SelectMany() and DefaultIfEmpty(), since LINQ has no direct left-join method.");
        Console.WriteLine();
        List<EmployeeWithDeptId> employees = [ new(1, "Alice", 10), new(2, "Bob", 20), new(3, "Charlie", 0) ];
            List<DepartmentWithId> departments = [ new(10, "Engineering"), new(20, "Sales") ];
        var result = Solve(employees, departments);
            foreach (var item in result)
                Console.WriteLine($"{item.EmployeeName}: {item.DepartmentName}");
        Console.WriteLine();
    }
}
