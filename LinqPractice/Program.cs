using LinqPractice;

if (args.Length > 0)
{
    ProcessCommandLineArgs(args);
    return;
}

// Interactive Mode
Console.Clear();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("===============================================================");
Console.WriteLine("              Welcome to C# LINQ Practice Suite!               ");
Console.WriteLine("      40 Coding Exercises & Solutions from PYnative.com        ");
Console.WriteLine("===============================================================");
Console.ResetColor();

while (true)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Select an option:");
    Console.ResetColor();
    Console.WriteLine("  1. Run All Exercises (Progress Overview)");
    Console.WriteLine("  2. Run Specific Exercise (1-40)");
    Console.WriteLine("  3. View Hint for an Exercise");
    Console.WriteLine("  4. View Solution & Explanation");
    Console.WriteLine("  5. Browse by Category");
    Console.WriteLine("  q. Exit");
    Console.Write("\nEnter choice: ");

    string? choice = Console.ReadLine()?.Trim().ToLowerInvariant();
    if (string.IsNullOrEmpty(choice) || choice == "q" || choice == "exit")
    {
        Console.WriteLine("\nHappy coding with LINQ!");
        break;
    }

    switch (choice)
    {
        case "1":
        case "all":
            LinqPracticeRunner.RunAll();
            break;

        case "2":
            Console.Write("Enter exercise number (1-40): ");
            if (int.TryParse(Console.ReadLine(), out int exNum))
            {
                LinqPracticeRunner.RunExercise(exNum);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid exercise number.");
                Console.ResetColor();
            }
            break;

        case "3":
            Console.Write("Enter exercise number (1-40) for hint: ");
            if (int.TryParse(Console.ReadLine(), out int hintNum))
            {
                LinqPracticeRunner.ShowHint(hintNum);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid exercise number.");
                Console.ResetColor();
            }
            break;

        case "4":
            Console.Write("Enter exercise number (1-40) for solution: ");
            if (int.TryParse(Console.ReadLine(), out int solNum))
            {
                LinqPracticeRunner.ShowSolution(solNum);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid exercise number.");
                Console.ResetColor();
            }
            break;

        case "5":
        case "cat":
            LinqPracticeRunner.ListCategories();
            break;

        default:
            if (int.TryParse(choice, out int directNum) && directNum >= 1 && directNum <= 40)
            {
                LinqPracticeRunner.RunExercise(directNum);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Unrecognized choice.");
                Console.ResetColor();
            }
            break;
    }
}

static void ProcessCommandLineArgs(string[] args)
{
    string command = args[0].ToLowerInvariant();

    if (command is "all" or "--all" or "-a")
    {
        LinqPracticeRunner.RunAll();
        return;
    }

    if (command is "cat" or "categories" or "--categories")
    {
        LinqPracticeRunner.ListCategories();
        return;
    }

    if (command is "hint" or "--hint" or "-h")
    {
        if (args.Length > 1 && int.TryParse(args[1], out int hNum))
            LinqPracticeRunner.ShowHint(hNum);
        else
            Console.WriteLine("Usage: dotnet run hint <number>");
        return;
    }

    if (command is "solution" or "--solution" or "-s")
    {
        if (args.Length > 1 && int.TryParse(args[1], out int sNum))
            LinqPracticeRunner.ShowSolution(sNum);
        else
            Console.WriteLine("Usage: dotnet run solution <number>");
        return;
    }

    if (int.TryParse(command, out int exNum))
    {
        LinqPracticeRunner.RunExercise(exNum);
        return;
    }

    Console.WriteLine("Usage:");
    Console.WriteLine("  dotnet run                  # Interactive menu");
    Console.WriteLine("  dotnet run all              # Run all 40 exercises");
    Console.WriteLine("  dotnet run <1-40>           # Run specific exercise");
    Console.WriteLine("  dotnet run hint <1-40>      # Show hints");
    Console.WriteLine("  dotnet run solution <1-40>  # Show solution & explanation");
    Console.WriteLine("  dotnet run categories       # List categories");
}
