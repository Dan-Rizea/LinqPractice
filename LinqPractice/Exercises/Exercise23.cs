using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 23: Finding Min and Max Price
/// 
/// Practice Problem: Find the minimum and maximum price in a list of Product objects.
/// Purpose: This exercise helps you practice using Min() and Max() with a selector to find the smallest and largest value of a specific property across a collection.
/// Given Input: Laptop ($999), Mouse ($15), Monitor ($250), Keyboard ($45)
/// Expected Output:
/// Finding the cheapest and most expensive product:
/// Cheapest Price = $15
/// Most Expensive Price = $999
/// Price range search completed successfully.
/// </summary>
public class Exercise23 : LinqExerciseBase
{
    public override int Number => 23;
    public override string Title => "Finding Min and Max Price";
    public override string Category => "Aggregation";
    public override string Problem => @"Find the minimum and maximum price in a list of Product objects.";
    public override string Purpose => @"This exercise helps you practice using Min() and Max() with a selector to find the smallest and largest value of a specific property across a collection.";
    public override string GivenInput => @"Laptop ($999), Mouse ($15), Monitor ($250), Keyboard ($45)";
    public override string ExpectedOutput => @"Finding the cheapest and most expensive product:
Cheapest Price = $15
Most Expensive Price = $999
Price range search completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Min() with a lambda selecting the Price property to find the cheapest product's price.",
        "Use Max() the same way to find the most expensive product's price.",
        "Both methods scan the whole collection in a single pass to find their result."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "products.Min(p => p.Price): Scans every product and returns the smallest Price value found.",
        "products.Max(p => p.Price): Scans every product and returns the largest Price value found.",
        "Why a selector: Both methods accept a selector, so they can compute the minimum or maximum of a specific property, rather than requiring the objects themselves to be directly comparable."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class Product
    {
        public string Name;
        public decimal Price;
        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
    class PriceRangeFinder
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>
            {
                new Product(""Laptop"", 999m),
                new Product(""Mouse"", 15m),
                new Product(""Monitor"", 250m),
                new Product(""Keyboard"", 45m)
            };
            Console.WriteLine(""Finding the cheapest and most expensive product:"");
            decimal minPrice = products.Min(p => p.Price);
            decimal maxPrice = products.Max(p => p.Price);
            Console.WriteLine($""Cheapest Price = ${minPrice}"");
            Console.WriteLine($""Most Expensive Price = ${maxPrice}"");
            Console.WriteLine(""Price range search completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 23: Finding Min and Max Price
    /// </summary>
    public static (decimal MinPrice, decimal MaxPrice) Solve(List<Product> products)
    {
            // TODO: Find the minimum and maximum price in the product list.
            var prods = products.OrderBy(p => p.Price);
            return (prods.ElementAt(0).Price, prods.ElementAt(prods.Count() - 1).Price);
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<Product> input = [
                new("Laptop", 999m),
                new("Mouse", 15m),
                new("Monitor", 250m),
                new("Keyboard", 45m)
            ];
            (decimal MinPrice, decimal MaxPrice) expected = (15m, 999m);
            var actual = Solve(input);
            if (actual != expected)
                return ExerciseTestResult.Failure($"Expected {expected} but got {actual}", actual.ToString(), expected.ToString());
            return ExerciseTestResult.Success("Found Min and Max prices correctly!", actual.ToString(), expected.ToString());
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
        Console.WriteLine($"=== Exercise 23: Finding Min and Max Price ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Min() and Max() with a selector to find the smallest and largest value of a specific property across a collection.");
        Console.WriteLine();
        List<Product> sampleInput = [
                new("Laptop", 999m),
                new("Mouse", 15m),
                new("Monitor", 250m),
                new("Keyboard", 45m)
            ];
        var (min, max) = Solve(sampleInput);
            Console.WriteLine($"Cheapest Price = ${min}");
            Console.WriteLine($"Most Expensive Price = ${max}");
        Console.WriteLine();
    }
}
