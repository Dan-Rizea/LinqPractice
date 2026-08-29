using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 5: Paginating a Product List
/// 
/// Practice Problem: Given a list of 100 products, skip the first 20 and take the next 10.
/// Purpose: This exercise helps you practice the Skip-then-Take pattern, the standard way to extract a single page of results from a larger sequence.
/// Given Input: A list of 100 products named “Product 1” through “Product 100”
/// Expected Output:
/// Skipping the first 20 products and taking the next 10:
/// Result: Product 21, Product 22, Product 23, Product 24, Product 25, Product 26, Product 27, Product 28, Product 29, Product 30
/// Pagination completed successfully.
/// </summary>
public class Exercise05 : LinqExerciseBase
{
    public override int Number => 5;
    public override string Title => "Paginating a Product List";
    public override string Category => "Partitioning";
    public override string Problem => @"Given a list of 100 products, skip the first 20 and take the next 10.";
    public override string Purpose => @"This exercise helps you practice the Skip-then-Take pattern, the standard way to extract a single page of results from a larger sequence.";
    public override string GivenInput => @"A list of 100 products named “Product 1” through “Product 100”";
    public override string ExpectedOutput => @"Skipping the first 20 products and taking the next 10:
Result: Product 21, Product 22, Product 23, Product 24, Product 25, Product 26, Product 27, Product 28, Product 29, Product 30
Pagination completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Enumerable.Range() combined with Select() to quickly generate 100 sample products.",
        "Chain Skip(20) to skip over the first 20 items.",
        "Chain Take(10) after Skip() to grab the next 10 items."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "Enumerable.Range(1, 100).Select(i => $\"Product {i}\"): Generates a sequence of 100 product names to simulate a large dataset.",
        "products.Skip(20): Skips over the first 20 elements in the list, leaving everything from the 21st item onward.",
        ".Take(10): Selects only the next 10 items after the skipped ones.",
        "Together: Skip() and Take() extract exactly one page of results from a larger sequence."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class ProductPaginationDemo
    {
        static void Main(string[] args)
        {
            List<string> products = Enumerable.Range(1, 100).Select(i => $""Product {i}"").ToList();
            Console.WriteLine(""Skipping the first 20 products and taking the next 10:"");
            List<string> pagedProducts = products.Skip(20).Take(10).ToList();
            Console.WriteLine($""Result: {string.Join("", "", pagedProducts)}"");
            Console.WriteLine(""Pagination completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 5: Paginating a Product List
    /// </summary>
    public static List<string> Solve(List<string> products, int pageNumber, int pageSize)
    {
            // TODO: Paginate the products list (1-indexed pageNumber) using Skip and Take.
            return products.Skip((pageNumber - 1)  * pageSize).Take(pageSize).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> products = Enumerable.Range(1, 100).Select(i => $"Product {i}").ToList();
            List<string> expected = Enumerable.Range(21, 10).Select(i => $"Product {i}").ToList();
            var actual = Solve(products, 3, 10);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Pagination failed for page 3, size 10.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Paginated products correctly!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 5: Paginating a Product List ===");
        Console.WriteLine($"Purpose: This exercise helps you practice the Skip-then-Take pattern, the standard way to extract a single page of results from a larger sequence.");
        Console.WriteLine();
        List<string> sampleInput = Enumerable.Range(1, 100).Select(i => $"Product {i}").ToList();
        var result = Solve(sampleInput, 3, 10);
            Console.WriteLine($"Page 3 (size 10): {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
