namespace Generics.UsageAndPatterns;

class Program
{
    private static void Main()
    {
        PrintTitle("Generics Usage and Patterns");

        ResultPattern();
        GenericRepositoryPattern();
        ObjectPoolPattern();
        ComparisonAndConversionPatterns();
        DelegatePatterns();
        RealLifeAnalogyScenario();
    }

    private static void ResultPattern()
    {
        PrintSection("Result<T> pattern");

        Result<Order> ok = Result<Order>.Ok(new Order(Guid.NewGuid(), "Laptop", 1));
        Result<Order> fail = Result<Order>.Fail("Stock service unavailable");

        Console.WriteLine($"Success result has value: {ok.Value?.ProductName}");
        Console.WriteLine($"Failure result error: {fail.Error}");
    }

    private static void GenericRepositoryPattern()
    {
        PrintSection("Repository<T> pattern");

        IRepository<Order> orders = new InMemoryRepository<Order>();
        var order = new Order(Guid.NewGuid(), "Keyboard", 2);
        orders.Add(order);

        Order? loaded = orders.GetById(order.Id);
        Console.WriteLine($"Loaded from repository: {loaded?.ProductName}, Qty={loaded?.Quantity}");
    }

    private static void ObjectPoolPattern()
    {
        PrintSection("ObjectPool<T> pattern");

        var ballPool = new ObjectPool<Ball>();

        Ball ball1 = ballPool.Rent();
        ball1.Radius = 5.0;
        Console.WriteLine($"Ball #1 area: {ball1.GetArea():F2}");
        ball1.Reset();
        ballPool.Return(ball1);

        Ball ball2 = ballPool.Rent();
        ball2.Radius = 2.5;
        Console.WriteLine($"Ball #2 area: {ball2.GetArea():F2}");
        Console.WriteLine($"Ball reused from pool instance: {ReferenceEquals(ball1, ball2)}");
        ball2.Reset();
        ballPool.Return(ball2);

        // Same generic pool idea, different object type.
        var markerPool = new ObjectPool<GameMarker>();
        GameMarker marker = markerPool.Rent();
        marker.Label = "SpawnPoint-A";
        marker.X = 15;
        marker.Y = 7;
        Console.WriteLine($"Marker: {marker.Label} at ({marker.X}, {marker.Y})");
        marker.Reset();
        markerPool.Return(marker);
    }

    private static void ComparisonAndConversionPatterns()
    {
        PrintSection("Comparer<T> variations + MapChain<TSource, TMiddle, TResult>");

        int minDefault = CompareHelpers.MinDefault(10, 3);
        Console.WriteLine($"Default comparer (int): Min(10, 3) = {minDefault}");

        string minIgnoreCase = CompareHelpers.MinWithComparer("beta", "Alpha", StringComparer.OrdinalIgnoreCase);
        Console.WriteLine($"Custom comparer (string ignore case): Min(beta, Alpha) = {minIgnoreCase}");

        var mouse = new PriceTag("Mouse", 30m);
        var keyboard = new PriceTag("Keyboard", 80m);
        PriceTag cheaper = CompareHelpers.MinWithComparer(
            mouse,
            keyboard,
            Comparer<PriceTag>.Create((a, b) => a.Price.CompareTo(b.Price)));
        Console.WriteLine($"Custom type comparer (by Price): Min(Mouse, Keyboard) = {cheaper.Name}");

        Order o1 = new(Guid.NewGuid(), "USB-C Cable", 2);
        Order o2 = new(Guid.NewGuid(), "Laptop Stand", 1);
        Order maxByQuantity = CompareHelpers.MaxByKey(o1, o2, x => x.Quantity);
        Console.WriteLine($"Key selector comparer (by Quantity): Max order = {maxByQuantity.ProductName}");

        Console.WriteLine("Comparer<T>.Create examples:");
        var tags = new List<PriceTag>
        {
            new("Mouse", 30m),
            new("Laptop", 1500m),
            new("Keyboard", 80m),
            new("Cable", 10m)
        };

        tags.Sort(Comparer<PriceTag>.Create((a, b) => a.Price.CompareTo(b.Price)));
        Console.WriteLine($"  1) Sort by price ascending: {string.Join(", ", tags.ConvertAll(t => t.Name))}");

        tags.Sort(Comparer<PriceTag>.Create((a, b) => b.Price.CompareTo(a.Price)));
        Console.WriteLine($"  2) Sort by price descending: {string.Join(", ", tags.ConvertAll(t => t.Name))}");

        tags.Sort(Comparer<PriceTag>.Create((a, b) =>
        {
            int byNameLength = a.Name.Length.CompareTo(b.Name.Length);
            return byNameLength != 0 ? byNameLength : string.Compare(a.Name, b.Name, StringComparison.Ordinal);
        }));
        Console.WriteLine($"  3) Sort by name length, then name: {string.Join(", ", tags.ConvertAll(t => t.Name))}");

        var output = MapHelpers.MapChain(
            " 42 ",
            s => int.Parse(s.Trim()),
            n => new { Value = n, IsEven = n % 2 == 0 });

        Console.WriteLine($"Anonymous projection: Value={output.Value}, IsEven={output.IsEven}");
    }

    private static void DelegatePatterns()
    {
        PrintSection("Generic delegate composition and wrappers");

        Func<string, string> trim = s => s.Trim();
        Func<string, int> length = s => s.Length;

        Func<string, int> trimThenLength = DelegateHelpers.Compose(trim, length);
        Console.WriteLine($"Compose result: {trimThenLength("  generics  ")}");

        Func<string, int> parse = int.Parse;
        Func<string, int> parseWithLogging = DelegateHelpers.WithLogging(parse, Console.WriteLine);
        int parsed = parseWithLogging("123");
        Console.WriteLine($"Parsed with logging wrapper: {parsed}");
    }

    private static void RealLifeAnalogyScenario()
    {
        PrintSection("Real-life analogy: parcel center");

        // Analogy:
        // - Generic repository = storage shelf that can keep any parcel type, as long as parcel has an ID.
        // - Generic delegate pipeline = conveyor belt steps (normalize label -> validate -> route).
        IRepository<Parcel> parcels = new InMemoryRepository<Parcel>();
        var incoming = new Parcel(Guid.NewGuid(), "  Street 15, Apt 3  ");
        parcels.Add(incoming);

        Func<string, string> normalizeAddress = s => s.Trim().ToUpperInvariant();
        Predicate<string> isAddressValid = s => s.Length >= 8;
        Action<string> route = label => Console.WriteLine($"Routing parcel to zone for: {label}");

        Parcel? stored = parcels.GetById(incoming.Id);
        if (stored is not null)
        {
            string normalized = normalizeAddress(stored.Address);
            if (isAddressValid(normalized))
            {
                route(normalized);
            }
        }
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

internal sealed class Order : IEntity
{
    public Order(Guid id, string productName, int quantity)
    {
        Id = id;
        ProductName = productName;
        Quantity = quantity;
    }

    public Guid Id { get; }
    public string ProductName { get; }
    public int Quantity { get; }
}

internal sealed class Parcel : IEntity
{
    public Parcel(Guid id, string address)
    {
        Id = id;
        Address = address;
    }

    public Guid Id { get; }
    public string Address { get; }
}

internal interface IEntity
{
    Guid Id { get; }
}

internal sealed class Result<T>
{
    private Result(bool success, T? value, string? error)
    {
        Success = success;
        Value = value;
        Error = error;
    }

    public bool Success { get; }
    public T? Value { get; }
    public string? Error { get; }

    public static Result<T> Ok(T value) => new(true, value, null);
    public static Result<T> Fail(string error) => new(false, default, error);
}

internal interface IRepository<T> where T : class, IEntity
{
    void Add(T entity);
    T? GetById(Guid id);
}

internal sealed class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly Dictionary<Guid, T> _store = new();
    public void Add(T entity) => _store[entity.Id] = entity;
    public T? GetById(Guid id) => _store.TryGetValue(id, out T? value) ? value : null;
}

internal sealed class ObjectPool<T> where T : class, new()
{
    private readonly Stack<T> _items = new();
    public T Rent() => _items.Count > 0 ? _items.Pop() : new T();
    public void Return(T item) => _items.Push(item);
}

internal sealed class Ball
{
    public double Radius { get; set; }

    public double GetArea() => Math.PI * Radius * Radius;

    public void Reset()
    {
        Radius = 0;
    }
}

internal sealed class GameMarker
{
    public string Label { get; set; } = string.Empty;
    public int X { get; set; }
    public int Y { get; set; }

    public void Reset()
    {
        Label = string.Empty;
        X = 0;
        Y = 0;
    }
}

internal sealed class PriceTag
{
    public PriceTag(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public string Name { get; }
    public decimal Price { get; }
}

internal static class CompareHelpers
{
    public static T MinDefault<T>(T left, T right)
        => Comparer<T>.Default.Compare(left, right) <= 0 ? left : right;

    public static T MinWithComparer<T>(T left, T right, IComparer<T> comparer)
        => comparer.Compare(left, right) <= 0 ? left : right;

    public static T MaxByKey<T, TKey>(
        T left,
        T right,
        Func<T, TKey> keySelector,
        IComparer<TKey>? comparer = null)
    {
        comparer ??= Comparer<TKey>.Default;
        TKey leftKey = keySelector(left);
        TKey rightKey = keySelector(right);
        return comparer.Compare(leftKey, rightKey) >= 0 ? left : right;
    }
}

internal static class MapHelpers
{
    public static TResult MapChain<TSource, TMiddle, TResult>(
        TSource source,
        Func<TSource, TMiddle> map1,
        Func<TMiddle, TResult> map2)
    {
        TMiddle middle = map1(source);
        return map2(middle);
    }
}

internal static class DelegateHelpers
{
    public static Func<TIn, TOut> Compose<TIn, TMiddle, TOut>(
        Func<TIn, TMiddle> first,
        Func<TMiddle, TOut> second)
        => input => second(first(input));

    public static Func<TIn, TOut> WithLogging<TIn, TOut>(
        Func<TIn, TOut> operation,
        Action<string> log)
    {
        return input =>
        {
            log($"Start: {typeof(TIn).Name} -> {typeof(TOut).Name}");
            TOut result = operation(input);
            log("End");
            return result;
        };
    }
}