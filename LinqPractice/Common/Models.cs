namespace LinqPractice.Common;

/// <summary>
/// Domain model for User representation.
/// </summary>
public record User(int Id, string Name, string Email);

/// <summary>
/// Domain model for Product representation.
/// </summary>
public record Product(string Name, decimal Price);

/// <summary>
/// Domain model for Book representation.
/// </summary>
public record Book(string Title, int Year, decimal Price);

/// <summary>
/// Domain model for Person representation.
/// </summary>
public record Person(string Name, int Age, string? City = null);

/// <summary>
/// Domain model for Employee representation with department and salary.
/// </summary>
public record Employee(string Name, string Department, decimal Salary);

/// <summary>
/// Model for department containing a list of employees.
/// </summary>
public record DepartmentWithEmployees(string Name, List<Employee> Employees);

/// <summary>
/// Model for Employee with DepartmentId foreign key.
/// </summary>
public record EmployeeWithDeptId(int Id, string Name, int DepartmentId);

/// <summary>
/// Model for Department with Id.
/// </summary>
public record DepartmentWithId(int Id, string DepartmentName);

/// <summary>
/// Model for Student.
/// </summary>
public record Student(int StudentId, string Name);

/// <summary>
/// Model for Course.
/// </summary>
public record Course(int StudentId, string CourseName);

/// <summary>
/// Model for Product Tax calculation results.
/// </summary>
public record ProductTaxInfo(string ProductName, decimal CalculatedTax);

/// <summary>
/// Model for Student & Course joined results.
/// </summary>
public record StudentCourseInfo(string StudentName, string CourseName);

/// <summary>
/// Model for Employee & Department joined results.
/// </summary>
public record EmployeeDeptInfo(string EmployeeName, string DepartmentName);
