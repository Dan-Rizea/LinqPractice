using LinqPractice.Common;

namespace LinqPractice.Exercises;

/// <summary>
/// Exercise 40: Splitting a List into Chunks
/// 
/// Practice Problem: Given a large list of integers, split it into smaller sub-lists (chunks) of exactly 5 elements each, using the Chunk operator.
/// Purpose: This exercise helps you practice using Chunk() to break a large sequence into fixed-size batches, useful for processing large datasets in manageable pieces.
/// Given Input: A list of integers from 1 to 12
/// Expected Output:
/// Splitting a list of 12 numbers into chunks of 5:
/// Chunk 1: 1, 2, 3, 4, 5
/// Chunk 2: 6, 7, 8, 9, 10
/// Chunk 3: 11, 12
/// Chunking completed successfully.
/// </summary>
public class Exercise40 : LinqExerciseBase
{
    public override int Number => 40;
    public override string Title => "Splitting a List into Chunks";
    public override string Category => "Partitioning";
    public override string Problem => @"Given a large list of integers, split it into smaller sub-lists (chunks) of exactly 5 elements each, using the Chunk operator.";
    public override string Purpose => @"This exercise helps you practice using Chunk() to break a large sequence into fixed-size batches, useful for processing large datasets in manageable pieces.";
    public override string GivenInput => @"A list of integers from 1 to 12";
    public override string ExpectedOutput => @"Splitting a list of 12 numbers into chunks of 5:
Chunk 1: 1, 2, 3, 4, 5
Chunk 2: 6, 7, 8, 9, 10
Chunk 3: 11, 12
Chunking completed successfully.";

    public override IReadOnlyList<string> Hints => new string[]
    {
        "Use the Chunk(5) method directly on the collection to split it into groups of 5.",
        "Each chunk is returned as its own array; the last chunk may contain fewer elements if the total isn't evenly divisible.",
        "Loop through the chunks and print each one's contents."
    };

    public override IReadOnlyList<string> Explanations => new string[]
    {
        "numbers.Chunk(5): Splits the sequence into consecutive groups of up to 5 elements each, returning a sequence of arrays.",
        "The final chunk: Contains whatever elements remain, which may be fewer than 5 if the total count doesn't divide evenly, as seen with the last chunk here containing only 2 numbers.",
        ".ToArray(): Converts the sequence of chunks into an array of arrays for easy indexed access.",
        "Why this matters: Chunk() is especially useful for batch processing large datasets in manageable, fixed-size groups."
    };

    public override string SolutionCode => @"using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqUtilities
{
    class ChunkingDemo
    {
        static void Main(string[] args)
        {
            List<int> numbers = Enumerable.Range(1, 12).ToList();
            Console.WriteLine(""Splitting a list of 12 numbers into chunks of 5:"");
            int[][] chunks = numbers.Chunk(5).ToArray();
            for (int i = 0; i < chunks.Length; i++)
            {
                Console.WriteLine($""Chunk {i + 1}: {string.Join("", "", chunks[i])}"");
            }
            Console.WriteLine(""Chunking completed successfully."");
        }
    }
}";

    /// <summary>
    /// Solve Exercise 40: Splitting a List into Chunks
    /// </summary>
    public static List<int[]> Solve(List<int> numbers, int chunkSize = 5)
    {
            // TODO: Split the list into sub-arrays (chunks) of size 'chunkSize' using Chunk.
            return numbers.Chunk(chunkSize).ToList();
    }

    public override ExerciseTestResult RunTest()
    {
        try
        {
            List<int> input = Enumerable.Range(1, 12).ToList();
            List<int[]> expected = [ [1, 2, 3, 4, 5], [6, 7, 8, 9, 10], [11, 12] ];
            var actual = Solve(input, 5);
            if (actual == null || actual.Count != expected.Count ||
                !SequencesEqual(actual[0], expected[0]) ||
                !SequencesEqual(actual[1], expected[1]) ||
                !SequencesEqual(actual[2], expected[2]))
            {
                return ExerciseTestResult.Failure("Chunking did not match expected subarrays.");
            }
            return ExerciseTestResult.Success("Split list into chunks successfully!");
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
        Console.WriteLine($"=== Exercise 40: Splitting a List into Chunks ===");
        Console.WriteLine($"Purpose: This exercise helps you practice using Chunk() to break a large sequence into fixed-size batches, useful for processing large datasets in manageable pieces.");
        Console.WriteLine();
        List<int> sampleInput = Enumerable.Range(1, 12).ToList();
        var chunks = Solve(sampleInput, 5);
            for (int i = 0; i < chunks.Count; i++)
                Console.WriteLine($"Chunk {i + 1}: {string.Join(", ", chunks[i])}");
        Console.WriteLine();
    }
}
