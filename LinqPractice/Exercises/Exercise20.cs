using System.Net.Http.Headers;
using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 20: Extracting File Extensions
/// 
/// Practice Problem: Given a list of file paths, extract just the file extensions dynamically.
/// Purpose: This exercise helps you practice combining LastIndexOf() and Substring() inside a Select() projection to extract a variable-length piece of each string.
/// Given Input: filePaths = "document.txt", "image.png", "archive.zip", "notes.txt", "photo.jpeg"
/// Expected Output:
/// Extracting file extensions dynamically:
/// Extensions: .txt, .png, .zip, .txt, .jpeg
/// Extraction completed successfully.
/// </summary>
public class Exercise20 : LinqExerciseBase
{
    public override int Number => 20;
    public override string Title => "Extracting File Extensions";
    public override string Category => "Projection";
    public override string Problem => @"Given a list of file paths, extract just the file extensions dynamically.";
    public override string Purpose => @"This exercise helps you practice combining LastIndexOf() and Substring() inside a Select() projection to extract a variable-length piece of each string.";
    public override string GivenInput => @"filePaths = ""document.txt"", ""image.png"", ""archive.zip"", ""notes.txt"", ""photo.jpeg""";
    public override string ExpectedOutput => @"Extracting file extensions dynamically:
Extensions: .txt, .png, .zip, .txt, .jpeg
Extraction completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use path.LastIndexOf('.') to find where the extension begins.",
        "Use path.Substring() starting from that index to extract the extension, including the period.",
        "Apply this inside a Select() lambda to process the whole list."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "path.LastIndexOf('.'): Finds the position of the final period in the file name, which marks the start of the extension.",
        "path.Substring(...): Extracts everything from that position to the end of the string, capturing the extension along with its leading period.",
        ".Select(path => ...): Applies this extraction logic to every file path in the list.",
        "Why LastIndexOf(): Using LastIndexOf() rather than IndexOf() correctly handles file names that contain multiple periods, such as \"archive.tar.gz\"."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class FileExtensionExtractor
    {
        static void Main(string[] args)
        {
            List<string> filePaths = new List<string>
            {
                ""document.txt"",
                ""image.png"",
                ""archive.zip"",
                ""notes.txt"",
                ""photo.jpeg""
            };
            Console.WriteLine(""Extracting file extensions dynamically:"");
            List<string> extensions = filePaths
                .Select(path => path.Substring(path.LastIndexOf('.')))
                .ToList();
            Console.WriteLine($""Extensions: {string.Join("", "", extensions)}"");
            Console.WriteLine(""Extraction completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 20: Extracting File Extensions
    /// </summary>
    public static List<string> Solve(List<string> filePaths)
    {
            // TODO: Extract just the file extensions (including leading dot, e.g. '.txt') from filePaths.
            return filePaths.Select(fp => fp.Substring(fp.LastIndexOf('.'))).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<string> input = ["document.txt", "image.png", "archive.zip", "notes.txt", "photo.jpeg"];
            List<string> expected = [".txt", ".png", ".zip", ".txt", ".jpeg"];
            var actual = Solve(input);
            if (!SequencesEqual(actual, expected))
                return ExerciseTestResult.Failure("Failed to extract file extensions.", string.Join(", ", actual), string.Join(", ", expected));
            return ExerciseTestResult.Success("Extracted file extensions successfully!", string.Join(", ", actual), string.Join(", ", expected));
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
        Console.WriteLine($"=== Exercise 20: Extracting File Extensions ===");
        Console.WriteLine($"Purpose: This exercise helps you practice combining LastIndexOf() and Substring() inside a Select() projection to extract a variable-length piece of each string.");
        Console.WriteLine();
        List<string> sampleInput = ["document.txt", "image.png", "archive.zip", "notes.txt", "photo.jpeg"];
        var result = Solve(sampleInput);
            Console.WriteLine($"Extensions: {string.Join(", ", result)}");
        Console.WriteLine();
    }
}
