namespace Generics.PagedQuery;

class Program
{
    public static void Main()
    {
        PrintSection("Generic paged query (employee directory API)");

        var employees = new List<Employee>
        {
            new("E01", "Anna", "Engineering", 4200m),
            new("E02", "Bob", "Sales", 3100m),
            new("E03", "Chris", "Engineering", 3900m),
            new("E04", "Diana", "HR", 2800m),
            new("E05", "Erik", "Engineering", 4500m),
            new("E06", "Fiona", "Sales", 3300m)
        };

        var options = new QueryOptions<Employee, decimal>
        {
            Filter = e => e.Department == "Engineering",
            OrderBy = e => e.Salary,
            Descending = true,
            Page = 1,
            PageSize = 2
        };

        PagedResult<Employee> page = QueryExecutor.Execute(employees, options);

        Console.WriteLine($"Page {page.Page}/{page.TotalPages}, total={page.TotalCount}");
        foreach (Employee e in page.Items)
        {
            Console.WriteLine($"  - {e.Name} ({e.Department}) salary={e.Salary}");
        }
    }

    private static void PrintSection(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"-- {text}");
    }
}

internal sealed class Employee
{
    public Employee(string id, string name, string department, decimal salary)
    {
        Id = id;
        Name = name;
        Department = department;
        Salary = salary;
    }

    public string Id { get; }
    public string Name { get; }
    public string Department { get; }
    public decimal Salary { get; }
}
