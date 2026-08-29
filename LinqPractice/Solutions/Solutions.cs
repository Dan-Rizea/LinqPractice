using LinqPractice.Common;

namespace LinqPractice.Solutions;

/// <summary>
/// Reference solutions for all 40 LINQ practice exercises.
/// </summary>
public static class Solutions
{
    /// <summary>
    /// Solution for Exercise 1: Filtering Even Numbers
    /// </summary>
    public static List<int> Solve01(List<int> numbers)
    {
        return numbers.Where(n => n % 2 == 0).ToList();
    }
    /// <summary>
    /// Solution for Exercise 2: Finding Long Words
    /// </summary>
    public static List<string> Solve02(List<string> words, int minLength = 5)
    {
        return words.Where(w => w.Length > minLength).ToList();
    }
    /// <summary>
    /// Solution for Exercise 3: Sorting Names in Reverse
    /// </summary>
    public static List<string> Solve03(List<string> names)
    {
        return names.OrderByDescending(name => name).ToList();
    }
    /// <summary>
    /// Solution for Exercise 4: Finding the Top 3 Unique Numbers
    /// </summary>
    public static List<int> Solve04(int[] numbers, int count = 3)
    {
        return numbers.Distinct().OrderByDescending(n => n).Take(count).ToList();
    }
    /// <summary>
    /// Solution for Exercise 5: Paginating a Product List
    /// </summary>
    public static List<string> Solve05(List<string> products, int pageNumber, int pageSize)
    {
        return products.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
    }
    /// <summary>
    /// Solution for Exercise 6: Finding Fruits Starting with A
    /// </summary>
    public static List<string> Solve06(string[] fruits)
    {
        return fruits.Where(f => f.StartsWith("A", StringComparison.OrdinalIgnoreCase)).ToList();
    }
    /// <summary>
    /// Solution for Exercise 7: Filtering Ages in a Range
    /// </summary>
    public static List<int> Solve07(List<int> ages, int minAge = 25, int maxAge = 35)
    {
        return ages.Where(age => age >= minAge && age <= maxAge).ToList();
    }
    /// <summary>
    /// Solution for Exercise 8: Squaring a List of Numbers
    /// </summary>
    public static List<int> Solve08(List<int> numbers)
    {
        return numbers.Select(n => n * n).ToList();
    }
    /// <summary>
    /// Solution for Exercise 9: Finding the First Match
    /// </summary>
    public static int Solve09(List<int> numbers)
    {
        return numbers.First(n => n > 25 && n % 2 != 0);
    }
    /// <summary>
    /// Solution for Exercise 10: Finding the Last Match
    /// </summary>
    public static string Solve10(List<string> words, int minLength = 5)
    {
        return words.Last(w => w.Length > minLength);
    }
    /// <summary>
    /// Solution for Exercise 11: Converting Strings to Uppercase
    /// </summary>
    public static List<string> Solve11(List<string> words)
    {
        return words.Select(w => w.ToUpper()).ToList();
    }
    /// <summary>
    /// Solution for Exercise 12: Projecting Object Properties
    /// </summary>
    public static List<string> Solve12(List<User> users)
    {
        return users.Select(u => u.Email).ToList();
    }
    /// <summary>
    /// Solution for Exercise 13: Creating Anonymous Types
    /// </summary>
    public static List<ProductTaxInfo> Solve13(List<Product> products, decimal taxRate = 0.15m)
    {
        return products.Select(p => new ProductTaxInfo(p.Name, p.Price * taxRate)).ToList();
    }
    /// <summary>
    /// Solution for Exercise 14: Flattening Nested Lists
    /// </summary>
    public static List<string> Solve14(List<DepartmentWithEmployees> departments)
    {
        return departments.SelectMany(d => d.Employees).Select(e => e.Name).ToList();
    }
    /// <summary>
    /// Solution for Exercise 15: Finding Unique Characters
    /// </summary>
    public static List<char> Solve15(string sentence)
    {
        return sentence.Where(c => c != ' ').Distinct().OrderBy(c => c).ToList();
    }
    /// <summary>
    /// Solution for Exercise 16: Projecting with Index
    /// </summary>
    public static List<string> Solve16(List<string> items)
    {
        return items.Select((value, index) => $"Index: {index}, Value: {value}").ToList();
    }
    /// <summary>
    /// Solution for Exercise 17: Zipping Two Arrays Together
    /// </summary>
    public static string[] Solve17(string[] firstNames, string[] lastNames)
    {
        return firstNames.Zip(lastNames, (first, last) => $"{first} {last}").ToArray();
    }
    /// <summary>
    /// Solution for Exercise 18: Extracting Unique Email Domains
    /// </summary>
    public static List<string> Solve18(List<string> emails)
    {
        return emails.Select(email => email.Split('@')[1]).Distinct().ToList();
    }
    /// <summary>
    /// Solution for Exercise 19: Flattening a 2D Array
    /// </summary>
    public static int[] Solve19(int[][] matrix)
    {
        return matrix.SelectMany(row => row).ToArray();
    }
    /// <summary>
    /// Solution for Exercise 20: Extracting File Extensions
    /// </summary>
    public static List<string> Solve20(List<string> filePaths)
    {
        return filePaths.Select(path => path.Substring(path.LastIndexOf('.'))).ToList();
    }
    /// <summary>
    /// Solution for Exercise 21: Summing Squares of Odd Numbers
    /// </summary>
    public static int Solve21(List<int> numbers)
    {
        return numbers.Where(n => n % 2 != 0).Select(n => n * n).Sum();
    }
    /// <summary>
    /// Solution for Exercise 22: Averaging Prices with a Condition
    /// </summary>
    public static decimal Solve22(List<Book> books, int yearThreshold = 2010)
    {
        return Math.Round(books.Where(b => b.Year > yearThreshold).Average(b => b.Price), 2);
    }
    /// <summary>
    /// Solution for Exercise 23: Finding Min and Max Price
    /// </summary>
    public static (decimal MinPrice, decimal MaxPrice) Solve23(List<Product> products)
    {
        return (products.Min(p => p.Price), products.Max(p => p.Price));
    }
    /// <summary>
    /// Solution for Exercise 24: Counting Matching Elements
    /// </summary>
    public static int Solve24(List<string> sentences, string keyword = "LINQ")
    {
        return sentences.Count(s => s.Contains(keyword));
    }
    /// <summary>
    /// Solution for Exercise 25: Joining Words with Aggregate
    /// </summary>
    public static string Solve25(List<string> words)
    {
        return words.Aggregate((current, next) => $"{current}, {next}");
    }
    /// <summary>
    /// Solution for Exercise 26: Calculating Factorial with LINQ
    /// </summary>
    public static int Solve26(int n)
    {
        return n <= 1 ? 1 : Enumerable.Range(1, n).Aggregate((acc, x) => acc * x);
    }
    /// <summary>
    /// Solution for Exercise 27: Summing Department Salaries
    /// </summary>
    public static decimal Solve27(List<Employee> employees, string department = "Engineering")
    {
        return employees.Where(e => e.Department == department).Sum(e => e.Salary);
    }
    /// <summary>
    /// Solution for Exercise 28: Counting Vowels with LINQ
    /// </summary>
    public static int Solve28(string text)
    {
        return text.Count(c => "aeiouAEIOU".Contains(c));
    }
    /// <summary>
    /// Solution for Exercise 29: Multiplying Numbers with Aggregate
    /// </summary>
    public static int Solve29(int[] numbers)
    {
        return numbers.Where(n => n != 0).Aggregate(1, (acc, x) => acc * x);
    }
    /// <summary>
    /// Solution for Exercise 30: Finding the Longest Word
    /// </summary>
    public static string Solve30(string[] words)
    {
        return words.MaxBy(w => w.Length) ?? string.Empty;
    }
    /// <summary>
    /// Solution for Exercise 31: Grouping People by Age
    /// </summary>
    public static Dictionary<int, List<string>> Solve31(List<Person> people)
    {
        return people.GroupBy(p => p.Age).ToDictionary(g => g.Key, g => g.Select(p => p.Name).ToList());
    }
    /// <summary>
    /// Solution for Exercise 32: Counting Words by Length
    /// </summary>
    public static Dictionary<int, int> Solve32(List<string> words)
    {
        return words.GroupBy(w => w.Length).ToDictionary(g => g.Key, g => g.Count());
    }
    /// <summary>
    /// Solution for Exercise 33: Joining Students and Courses
    /// </summary>
    public static List<StudentCourseInfo> Solve33(List<Student> students, List<Course> courses)
    {
        return students.Join(courses, s => s.StudentId, c => c.StudentId, (s, c) => new StudentCourseInfo(s.Name, c.CourseName)).ToList();
    }
    /// <summary>
    /// Solution for Exercise 34: Left Joining Employees and Departments
    /// </summary>
    public static List<EmployeeDeptInfo> Solve34(List<EmployeeWithDeptId> employees, List<DepartmentWithId> departments)
    {
        return employees
                .GroupJoin(
                    departments,
                    e => e.DepartmentId,
                    d => d.Id,
                    (e, depts) => new { e.Name, MatchedDepartments = depts }
                )
                .SelectMany(
                    x => x.MatchedDepartments.DefaultIfEmpty(),
                    (x, d) => new EmployeeDeptInfo(x.Name, d?.DepartmentName ?? "No Department")
                )
                .ToList();
    }
    /// <summary>
    /// Solution for Exercise 35: Finding Common Numbers
    /// </summary>
    public static List<int> Solve35(List<int> listA, List<int> listB)
    {
        return listA.Intersect(listB).ToList();
    }
    /// <summary>
    /// Solution for Exercise 36: Finding Missing Products
    /// </summary>
    public static List<string> Solve36(List<string> inventoryA, List<string> inventoryB)
    {
        return inventoryA.Except(inventoryB).ToList();
    }
    /// <summary>
    /// Solution for Exercise 37: Combining Lists Without Duplicates
    /// </summary>
    public static List<string> Solve37(List<string> listA, List<string> listB)
    {
        return listA.Union(listB).ToList();
    }
    /// <summary>
    /// Solution for Exercise 38: Finding the Most Frequent Number
    /// </summary>
    public static int Solve38(int[] numbers)
    {
        return numbers.GroupBy(n => n).OrderByDescending(g => g.Count()).First().Key;
    }
    /// <summary>
    /// Solution for Exercise 39: Finding the Highest Paid Employee per Department
    /// </summary>
    public static List<Employee> Solve39(List<Employee> employees)
    {
        return employees.GroupBy(e => e.Department).Select(g => g.MaxBy(e => e.Salary)!).ToList();
    }
    /// <summary>
    /// Solution for Exercise 40: Splitting a List into Chunks
    /// </summary>
    public static List<int[]> Solve40(List<int> numbers, int chunkSize = 5)
    {
        return numbers.Chunk(chunkSize).ToList();
    }
}
