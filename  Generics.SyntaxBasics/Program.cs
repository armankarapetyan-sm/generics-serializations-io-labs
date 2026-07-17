namespace Generics.SyntaxBasics;

class Program
{
    private static void Main()
    {
        PrintTitle("Generics Syntax Basics");

        GenericClassAndMethodSyntax();
        OpenVsClosedGenerics();
        ConstraintsWalkthrough();
        ComparableExample();
    }
    
    private static void GenericClassAndMethodSyntax()
    {
        PrintSection("Generic class and generic method");

        var intBox = new Box<int>(42);
        var textBox = new Box<string>("hello");
        Console.WriteLine($"Box<int>: {intBox.Value}");
        Console.WriteLine($"Box<string>: {textBox.Value}");

        int a = 1;
        int b = 2;
        Console.WriteLine($"Before Swap: a={a}, b={b}");
        GenericAlgorithms.Swap(ref a, ref b);
        Console.WriteLine($"After Swap:  a={a}, b={b}");

        string echoed = GenericAlgorithms.Echo("generic method");
        Console.WriteLine($"Echo result: {echoed}");
    }

    private static void OpenVsClosedGenerics()
    {
        PrintSection("Open vs closed generics");

        Type open = typeof(Dictionary<,>);
        Type closed = typeof(Dictionary<string, int>);
        Type closedViaFactory = open.MakeGenericType(typeof(string), typeof(int));

        Console.WriteLine($"Open type:   {open}");
        Console.WriteLine($"Closed type: {closed}");
        Console.WriteLine($"Closed via MakeGenericType equals closed: {closedViaFactory == closed}");
    }

    private static void ConstraintsWalkthrough()
    {
        PrintSection("Constraints");

        string? maybeNull = null;
        Console.WriteLine($"Reference constraint check: {ConstraintSamples.IsNull(maybeNull)}");

        int value = 7;
        int? wrapped = ConstraintSamples.ToNullable(value);
        Console.WriteLine($"Struct constraint check: {wrapped}");

        var user = ConstraintSamples.CreateWithNew<User>();
        Console.WriteLine($"new() constraint check: created {user.GetType().Name}");
    }

    private static void ComparableExample()
    {
        PrintSection("IComparable<T> constraint usage");

        var p1 = new Product("Laptop", 1200m);
        var p2 = new Product("Mouse", 35m);
        Product expensive = GenericAlgorithms.Max(p1, p2);

        Console.WriteLine($"More expensive product: {expensive.Name} (${expensive.Price})");
    }

    private static void PrintTitle(string text)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 60));
        Console.WriteLine(text);
        Console.WriteLine(new string('=', 60));
    }

    private static void PrintSection(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"-- {text}");
    }
}

internal sealed class Box<T>
{
    public Box(T value) => Value = value;
    public T Value { get; }
}

internal static class GenericAlgorithms
{
    public static T Echo<T>(T value) => value;

    public static void Swap<T>(ref T left, ref T right)
    {
        T tmp = left;
        left = right;
        right = tmp;
    }

    public static T Max<T>(T left, T right) where T : IComparable<T>
        => left.CompareTo(right) >= 0 ? left : right;
}

internal static class ConstraintSamples
{
    public static bool IsNull<T>(T? value) where T : class => value is null;
    public static T? ToNullable<T>(T value) where T : struct => value;
    public static T CreateWithNew<T>() where T : new() => new();
}

internal sealed class User
{
}

internal sealed class Product : IComparable<Product>
{
    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public string Name { get; }
    public decimal Price { get; }

    public int CompareTo(Product? other)
    {
        if (other is null)
        {
            return 1;
        }

        return Price.CompareTo(other.Price);
    }
}