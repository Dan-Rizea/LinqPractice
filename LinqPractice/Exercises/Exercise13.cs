using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 13: Creating Anonymous Types
/// 
/// Practice Problem: Convert a list of Product objects into a list of anonymous types containing only ProductName and CalculatedTax (Price * 0.15).
/// Purpose: This exercise helps you practice projecting into an anonymous type, a quick way to reshape data into a new, temporary structure without defining a separate class.
/// Given Input: Laptop ($1000), Mouse ($20), Keyboard ($50)
/// Expected Output:
/// Projecting products into anonymous types with calculated tax:
/// Laptop: Tax = $150.00
/// Mouse: Tax = $3.00
/// Keyboard: Tax = $7.50
/// Anonymous type projection completed successfully.
/// </summary>
public class Exercise13 : LinqExerciseBase
{
    public override int Number => 13;
    public override string Title => "Creating Anonymous Types";
    public override string Category => "Projection";
    public override string Problem => @"Convert a list of Product objects into a list of anonymous types containing only ProductName and CalculatedTax (Price * 0.15).";
    public override string Purpose => @"This exercise helps you practice projecting into an anonymous type, a quick way to reshape data into a new, temporary structure without defining a separate class.";
    public override string GivenInput => @"Laptop ($1000), Mouse ($20), Keyboard ($50)";
    public override string ExpectedOutput => @"Projecting products into anonymous types with calculated tax:
Laptop: Tax = $150.00
Mouse: Tax = $3.00
Keyboard: Tax = $7.50
Anonymous type projection completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use Select() with a lambda that returns new { ... } instead of an existing class.",
        "Give the anonymous type two properties: ProductName and CalculatedTax.",
        "Calculate CalculatedTax as p.Price * 0.15m directly inside the projection."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "products.Select(p => new { ProductName = ..., CalculatedTax = ... }): Projects each Product into a new anonymous type containing only the two computed fields needed.",
        "new { ... } (without a class name): Creates an anonymous type on the fly, useful when you only need a temporary shape for your data.",
        "p.Price * 0.15m: Calculates the tax for each product as part of the projection itself.",
        "var productTaxInfo: Since anonymous types have no explicit name, var is required to hold the result."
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
    class AnonymousTypeDemo
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>
            {
                new Product(""Laptop"", 1000m),
                new Product(""Mouse"", 20m),
                new Product(""Keyboard"", 50m)
            };
            Console.WriteLine(""Projecting products into anonymous types with calculated tax:"");
            var productTaxInfo = products.Select(p => new
            {
                ProductName = p.Name,
                CalculatedTax = p.Price * 0.15m
            });
            foreach (var item in productTaxInfo)
            {
                Console.WriteLine($""{item.ProductName}: Tax = ${item.CalculatedTax}"");
            }
            Console.WriteLine(""Anonymous type projection completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 13: Creating Anonymous Types
    /// </summary>
    public static List<ProductTaxInfo> Solve(List<Product> products, decimal taxRate = 0.15m)
    {
            // TODO: Project each Product into ProductTaxInfo with ProductName and CalculatedTax (Price * taxRate).
            return products.Select(p => new ProductTaxInfo(p.Name, p.Price * taxRate)).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<Product> input = [
                new("Laptop", 1000m),
                new("Mouse", 20m),
                new("Keyboard", 50m)
            ];
            List<ProductTaxInfo> expected = [
                new("Laptop", 150m),
                new("Mouse", 3m),
                new("Keyboard", 7.5m)
            ];
            var actual = Solve(input, 0.15m);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to project product tax info.", string.Join("; ", actual), string.Join("; ", expected));
            return ExerciseTestResult.Success("Projected product tax info successfully!", string.Join("; ", actual), string.Join("; ", expected));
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
        Console.WriteLine($"=== Exercise 13: Creating Anonymous Types ===");
        Console.WriteLine($"Purpose: This exercise helps you practice projecting into an anonymous type, a quick way to reshape data into a new, temporary structure without defining a separate class.");
        Console.WriteLine();
        List<Product> sampleInput = [
                new("Laptop", 1000m),
                new("Mouse", 20m),
                new("Keyboard", 50m)
            ];
        var result = Solve(sampleInput, 0.15m);
            foreach (var item in result)
                Console.WriteLine($"{item.ProductName}: Tax = ${item.CalculatedTax}");
        Console.WriteLine();
    }
}
