using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 33: Joining Students and Courses
/// 
/// Practice Problem: Given a list of Student objects and Course objects, perform an inner join to list student names alongside their courses.
/// Purpose: This exercise helps you practice Join(), LINQ's equivalent of a SQL inner join, matching elements from two sequences based on a shared key.
/// Given Input: Students: (1, Alice), (2, Bob), (3, Charlie). Courses: (1, Math), (1, Science), (2, History), (4, Art)
/// Expected Output:
/// Performing an inner join between students and courses:
/// Alice: Math
/// Alice: Science
/// Bob: History
/// Inner join completed successfully.
/// </summary>
public class Exercise33 : LinqExerciseBase
{
    public override int Number => 33;
    public override string Title => "Joining Students and Courses";
    public override string Category => "Joining";
    public override string Problem => @"Given a list of Student objects and Course objects, perform an inner join to list student names alongside their courses.";
    public override string Purpose => @"This exercise helps you practice Join(), LINQ's equivalent of a SQL inner join, matching elements from two sequences based on a shared key.";
    public override string GivenInput => @"Students: (1, Alice), (2, Bob), (3, Charlie). Courses: (1, Math), (1, Science), (2, History), (4, Art)";
    public override string ExpectedOutput => @"Performing an inner join between students and courses:
Alice: Math
Alice: Science
Bob: History
Inner join completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Join(), passing the second collection, a key selector for each side, and a result selector.",
        "The key selectors should return StudentId from both the student and the course.",
        "Only pairs where both a student and a course share the same StudentId appear in the result."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "students.Join(courses, student => student.StudentId, course => course.StudentId, (student, course) => ...): Matches each student to every course sharing the same StudentId, similar to a SQL inner join.",
        "The two key selectors: Specify which property from each sequence should be used as the join key.",
        "(student, course) => new { student.Name, course.CourseName }: Defines the shape of the combined result for each matching pair.",
        "Result: Charlie has no courses and the course for StudentId 4 has no matching student, so neither appears in the result; only pairs where both sides match are included."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class Student
    {
        public int StudentId;
        public string Name;
        public Student(int studentId, string name)
        {
            StudentId = studentId;
            Name = name;
        }
    }
    class Course
    {
        public int StudentId;
        public string CourseName;
        public Course(int studentId, string courseName)
        {
            StudentId = studentId;
            CourseName = courseName;
        }
    }
    class InnerJoinDemo
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
            {
                new Student(1, ""Alice""),
                new Student(2, ""Bob""),
                new Student(3, ""Charlie"")
            };
            List<Course> courses = new List<Course>
            {
                new Course(1, ""Math""),
                new Course(1, ""Science""),
                new Course(2, ""History""),
                new Course(4, ""Art"")
            };
            Console.WriteLine(""Performing an inner join between students and courses:"");
            var studentCourses = students.Join(
                courses,
                student => student.StudentId,
                course => course.StudentId,
                (student, course) => new { student.Name, course.CourseName }
            );
            foreach (var entry in studentCourses)
            {
                Console.WriteLine($""{entry.Name}: {entry.CourseName}"");
            }
            Console.WriteLine(""Inner join completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 33: Joining Students and Courses
    /// </summary>
    public static List<StudentCourseInfo> Solve(List<Student> students, List<Course> courses)
    {
            // TODO: Perform an inner join between students and courses on StudentId.
            return students.Join(courses, 
                student => student.StudentId, 
                course => course.StudentId,
                (student, course) => new StudentCourseInfo(student.Name, course.CourseName)
            ).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<Student> students = [ new(1, "Alice"), new(2, "Bob"), new(3, "Charlie") ];
            List<Course> courses = [ new(1, "Math"), new(1, "Science"), new(2, "History"), new(4, "Art") ];
            List<StudentCourseInfo> expected = [
                new("Alice", "Math"),
                new("Alice", "Science"),
                new("Bob", "History")
            ];
            var actual = Solve(students, courses);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Inner join result mismatch.", string.Join("; ", actual), string.Join("; ", expected));
            return ExerciseTestResult.Success("Performed inner join successfully!", string.Join("; ", actual), string.Join("; ", expected));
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
        Console.WriteLine($"=== Exercise 33: Joining Students and Courses ===");
        Console.WriteLine($"Purpose: This exercise helps you practice Join(), LINQ's equivalent of a SQL inner join, matching elements from two sequences based on a shared key.");
        Console.WriteLine();
        List<Student> students = [ new(1, "Alice"), new(2, "Bob"), new(3, "Charlie") ];
            List<Course> courses = [ new(1, "Math"), new(1, "Science"), new(2, "History"), new(4, "Art") ];
        var result = Solve(students, courses);
            foreach (var item in result)
                Console.WriteLine($"{item.StudentName}: {item.CourseName}");
        Console.WriteLine();
    }
}
