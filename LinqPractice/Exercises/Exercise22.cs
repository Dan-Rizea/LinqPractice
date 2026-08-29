using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 22: Averaging Prices with a Condition
/// 
/// Practice Problem: Given a list of Book objects, find the average price of books published after the year 2010.
/// Purpose: This exercise helps you practice combining Where() with Average(), filtering a collection before aggregating it.
/// Given Input: Clean Code (2008, $35), The Pragmatic Programmer (2019, $40), C# in Depth (2019, $45), Design Patterns (1994, $50), Refactoring (2018, $42)
/// Expected Output:
/// Calculating average price of books published after 2010:
/// Average Price = $42.33
/// Calculation completed successfully.
/// </summary>
public class Exercise22 : LinqExerciseBase
{
    public override int Number => 22;
    public override string Title => "Averaging Prices with a Condition";
    public override string Category => "Aggregation";
    public override string Problem => @"Given a list of Book objects, find the average price of books published after the year 2010.";
    public override string Purpose => @"This exercise helps you practice combining Where() with Average(), filtering a collection before aggregating it.";
    public override string GivenInput => @"Clean Code (2008, $35), The Pragmatic Programmer (2019, $40), C# in Depth (2019, $45), Design Patterns (1994, $50), Refactoring (2018, $42)";
    public override string ExpectedOutput => @"Calculating average price of books published after 2010:
Average Price = $42.33
Calculation completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Where() to filter books published after the year 2010.",
        "Chain Average() with a lambda that selects the Price property: b => b.Price.",
        "Average() computes the mean directly over the filtered results."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "books.Where(b => b.Year > 2010): Filters the list down to only books published after 2010.",
        ".Average(b => b.Price): Calculates the average of the Price property across the filtered books.",
        "Why this works: Because Average() accepts a selector directly, there's no need for a separate Select() step before calling it."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class Book
    {
        public string Title;
        public int Year;
        public decimal Price;
        public Book(string title, int year, decimal price)
        {
            Title = title;
            Year = year;
            Price = price;
        }
    }
    class AveragePriceCalculator
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book(""Clean Code"", 2008, 35m),
                new Book(""The Pragmatic Programmer"", 2019, 40m),
                new Book(""C# in Depth"", 2019, 45m),
                new Book(""Design Patterns"", 1994, 50m),
                new Book(""Refactoring"", 2018, 42m)
            };
            Console.WriteLine(""Calculating average price of books published after 2010:"");
            decimal averagePrice = books
                .Where(b => b.Year > 2010)
                .Average(b => b.Price);
            Console.WriteLine($""Average Price = ${averagePrice:F2}"");
            Console.WriteLine(""Calculation completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 22: Averaging Prices with a Condition
    /// </summary>
    public static decimal Solve(List<Book> books, int yearThreshold = 2010)
    {
            // TODO: Calculate the average price of books published strictly after yearThreshold (rounded to 2 decimals).
            return books.Where(b => b.Year > yearThreshold).Average(b => b.Price);
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<Book> input = [
                new("Clean Code", 2008, 35m),
                new("The Pragmatic Programmer", 2019, 40m),
                new("C# in Depth", 2019, 45m),
                new("Design Patterns", 1994, 50m),
                new("Refactoring", 2018, 42m)
            ];
            decimal expected = 42.33m;
            var actual = Solve(input, 2010);
            if (Math.Abs(actual - expected) > 0.01m)
                return ExerciseTestResult.Failure($"Expected ~{expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Calculated average price correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 22: Averaging Prices with a Condition ===");
        Console.WriteLine($"Purpose: This exercise helps you practice combining Where() with Average(), filtering a collection before aggregating it.");
        Console.WriteLine();
        List<Book> sampleInput = [
                new("Clean Code", 2008, 35m),
                new("The Pragmatic Programmer", 2019, 40m),
                new("C# in Depth", 2019, 45m),
                new("Design Patterns", 1994, 50m),
                new("Refactoring", 2018, 42m)
            ];
        var result = Solve(sampleInput, 2010);
            Console.WriteLine($"Average Price = ${result:F2}");
        Console.WriteLine();
    }
}
