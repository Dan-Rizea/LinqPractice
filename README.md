# C# LINQ Practice Suite (40 Coding Problems)

A comprehensive, interactive C# practice framework based on [PYnative's 40 C# LINQ Exercises](https://pynative.com/csharp-linq-exercises/).

## 🚀 Quick Start

From the `LinqPractice` directory:

```bash
# Launch interactive menu
dotnet run

# Run all exercises and see progress dashboard
dotnet run all

# Run and verify a specific exercise (e.g. Exercise 5)
dotnet run 5

# View hints for an exercise without revealing the solution
dotnet run hint 5

# View reference solution & detailed explanation
dotnet run solution 5

# List all categories and exercises
dotnet run categories
```

---

## 🛠 How to Practice

1. Open `Exercises/ExerciseXX.cs` in your editor.
2. Read the doc comment describing the problem, purpose, input, and expected output.
3. Write your LINQ solution inside the `Solve(...)` method.
4. Run `dotnet run XX` (or `dotnet run all`) to test your solution against test cases!
5. If you're stuck, check `dotnet run hint XX` or `dotnet run solution XX`.

---

## 📚 Exercise Index & Topics

| # | Exercise Title | LINQ Operators | Category |
|---|---|---|---|
| 01 | Filtering Even Numbers | `Where` | Filtering |
| 02 | Finding Long Words | `Where`, `Length` | Filtering |
| 03 | Sorting Names in Reverse | `OrderByDescending` | Sorting |
| 04 | Finding the Top 3 Unique Numbers | `Distinct`, `OrderByDescending`, `Take` | Filtering & Sorting |
| 05 | Paginating a Product List | `Skip`, `Take` | Partitioning |
| 06 | Finding Fruits Starting with A | `Where`, `StartsWith` | Filtering |
| 07 | Filtering Ages in a Range | `Where` | Filtering |
| 08 | Squaring a List of Numbers | `Select` | Projection |
| 09 | Finding the First Match | `First` / `FirstOrDefault` | Element Operators |
| 10 | Finding the Last Match | `Last` / `LastOrDefault` | Element Operators |
| 11 | Converting Strings to Uppercase | `Select`, `ToUpper` | Projection |
| 12 | Projecting Object Properties | `Select` | Projection |
| 13 | Creating Anonymous Types | `Select`, anonymous objects | Projection |
| 14 | Flattening Nested Lists | `SelectMany` | Projection |
| 15 | Finding Unique Characters | `Where`, `Distinct`, `OrderBy` | Set Operations |
| 16 | Projecting with Index | `Select((val, idx) => ...)` | Projection |
| 17 | Zipping Two Arrays Together | `Zip` | Projection |
| 18 | Extracting Unique Email Domains | `Select`, `Distinct` | Set Operations |
| 19 | Flattening a 2D Array | `SelectMany` | Projection |
| 20 | Extracting File Extensions | `Select`, `Substring` | Projection |
| 21 | Summing Squares of Odd Numbers | `Where`, `Select`, `Sum` | Aggregation |
| 22 | Averaging Prices with a Condition | `Where`, `Average` | Aggregation |
| 23 | Finding Min and Max Price | `Min`, `Max` | Aggregation |
| 24 | Counting Matching Elements | `Count` | Aggregation |
| 25 | Joining Words with Aggregate | `Aggregate` | Aggregation |
| 26 | Calculating Factorial with LINQ | `Enumerable.Range`, `Aggregate` | Aggregation |
| 27 | Summing Department Salaries | `Where`, `Sum` | Aggregation |
| 28 | Counting Vowels with LINQ | `Count`, `Contains` | Aggregation |
| 29 | Multiplying Numbers with Aggregate | `Where`, `Aggregate` | Aggregation |
| 30 | Finding the Longest Word | `MaxBy` | Aggregation |
| 31 | Grouping People by Age | `GroupBy`, `ToDictionary` | Grouping |
| 32 | Counting Words by Length | `GroupBy`, `ToDictionary` | Grouping |
| 33 | Joining Students and Courses | `Join` (Inner Join) | Joining |
| 34 | Left Joining Employees & Depts | `GroupJoin`, `SelectMany`, `DefaultIfEmpty` | Joining |
| 35 | Finding Common Numbers | `Intersect` | Set Operations |
| 36 | Finding Missing Products | `Except` | Set Operations |
| 37 | Combining Lists Without Duplicates | `Union` | Set Operations |
| 38 | Finding the Most Frequent Number | `GroupBy`, `OrderByDescending`, `First` | Grouping |
| 39 | Highest Paid Employee per Dept | `GroupBy`, `MaxBy` | Grouping |
| 40 | Splitting a List into Chunks | `Chunk` | Partitioning |

---

## 📁 Solution Reference

All reference solutions and explanations are located in `Solutions/Solutions.cs` and can also be inspected via the CLI (`dotnet run solution <number>`).
