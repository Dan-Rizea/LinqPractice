using LinqPractice.Common;
using LinqPractice.Exercises;

namespace LinqPractice;

public static class LinqPracticeRunner
{
    public static readonly IReadOnlyList<ILinqExercise> AllExercises = new ILinqExercise[]
    {
        new Exercise01(),
        new Exercise02(),
        new Exercise03(),
        new Exercise04(),
        new Exercise05(),
        new Exercise06(),
        new Exercise07(),
        new Exercise08(),
        new Exercise09(),
        new Exercise10(),
        new Exercise11(),
        new Exercise12(),
        new Exercise13(),
        new Exercise14(),
        new Exercise15(),
        new Exercise16(),
        new Exercise17(),
        new Exercise18(),
        new Exercise19(),
        new Exercise20(),
        new Exercise21(),
        new Exercise22(),
        new Exercise23(),
        new Exercise24(),
        new Exercise25(),
        new Exercise26(),
        new Exercise27(),
        new Exercise28(),
        new Exercise29(),
        new Exercise30(),
        new Exercise31(),
        new Exercise32(),
        new Exercise33(),
        new Exercise34(),
        new Exercise35(),
        new Exercise36(),
        new Exercise37(),
        new Exercise38(),
        new Exercise39(),
        new Exercise40()
    };

    public static readonly IReadOnlyDictionary<string, List<ILinqExercise>> Categories = 
        AllExercises.GroupBy(e => e.Category).ToDictionary(g => g.Key, g => g.ToList());

    public static void RunAll()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("===============================================================");
        Console.WriteLine("               Running All 40 LINQ Exercises                   ");
        Console.WriteLine("===============================================================");
        Console.ResetColor();

        int passed = 0, pending = 0, failed = 0;

        foreach (var ex in AllExercises)
        {
            var result = ex.RunTest();
            if (result.Passed)
            {
                passed++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("  [PASS] ");
                Console.ResetColor();
                Console.WriteLine($"Ex {ex.Number,2}: {ex.Title,-45} ({ex.Category})");
            }
            else if (result.NotImplemented)
            {
                pending++;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("  [TODO] ");
                Console.ResetColor();
                Console.WriteLine($"Ex {ex.Number,2}: {ex.Title,-45} ({ex.Category})");
            }
            else
            {
                failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("  [FAIL] ");
                Console.ResetColor();
                Console.WriteLine($"Ex {ex.Number,2}: {ex.Title,-45} - {result.Message}");
            }
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("------------------------- Summary -----------------------------");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  Passed:      {passed,2} / {AllExercises.Count}");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  Pending:     {pending,2} / {AllExercises.Count}");
        if (failed > 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Failed:      {failed,2} / {AllExercises.Count}");
        }
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("===============================================================");
        Console.ResetColor();
    }

    public static void RunExercise(int number)
    {
        var ex = AllExercises.FirstOrDefault(e => e.Number == number);
        if (ex == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: Exercise {number} not found (Valid range: 1-40).");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n===============================================================");
        Console.WriteLine($"  Exercise {ex.Number}: {ex.Title} [{ex.Category}]");
        Console.WriteLine($"===============================================================");
        Console.ResetColor();

        Console.WriteLine($"Problem:  {ex.Problem}");
        Console.WriteLine($"Purpose:  {ex.Purpose}");
        Console.WriteLine($"Input:    {ex.GivenInput}");
        Console.WriteLine("\nExpected Output:");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(ex.ExpectedOutput);
        Console.ResetColor();
        Console.WriteLine("---------------------------------------------------------------");

        var result = ex.RunTest();
        if (result.Passed)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n RESULT: PASSED! {result.Message}");
            Console.ResetColor();
            if (!string.IsNullOrEmpty(result.ActualOutput))
            {
                Console.WriteLine($"Output: {result.ActualOutput}");
            }
        }
        else if (result.NotImplemented)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n STATUS: Pending Implementation (Not Implemented Yet)");
            Console.ResetColor();
            Console.WriteLine($"File to edit: Exercises/Exercise{ex.Number:D2}.cs");
            Console.WriteLine($"Tip: Run 'dotnet run hint {ex.Number}' for hints!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n RESULT: FAILED! {result.Message}");
            Console.ResetColor();
            if (result.ExpectedOutput != null)
                Console.WriteLine($"Expected: {result.ExpectedOutput}");
            if (result.ActualOutput != null)
                Console.WriteLine($"Actual:   {result.ActualOutput}");
        }
    }

    public static void ShowHint(int number)
    {
        var ex = AllExercises.FirstOrDefault(e => e.Number == number);
        if (ex == null)
        {
            Console.WriteLine($"Exercise {number} not found.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n--- Hints for Exercise {ex.Number}: {ex.Title} ---");
        Console.ResetColor();
        for (int i = 0; i < ex.Hints.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {ex.Hints[i]}");
        }
    }

    public static void ShowSolution(int number)
    {
        var ex = AllExercises.FirstOrDefault(e => e.Number == number);
        if (ex == null)
        {
            Console.WriteLine($"Exercise {number} not found.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"\n===============================================================");
        Console.WriteLine($"  SOLUTION & EXPLANATION: Exercise {ex.Number}: {ex.Title}");
        Console.WriteLine($"===============================================================");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(ex.SolutionCode);
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nKey Explanation Points:");
        Console.ResetColor();
        for (int i = 0; i < ex.Explanations.Count; i++)
        {
            Console.WriteLine($"  * {ex.Explanations[i]}");
        }
    }

    public static void ListCategories()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n================== Categories & Exercises =====================");
        Console.ResetColor();

        foreach (var (cat, list) in Categories)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n[ {cat} ] ({list.Count} exercises)");
            Console.ResetColor();
            foreach (var ex in list)
            {
                Console.WriteLine($"  Ex {ex.Number,2}: {ex.Title}");
            }
        }
    }
}
