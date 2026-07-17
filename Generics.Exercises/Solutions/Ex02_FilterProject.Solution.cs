namespace Generics.Exercises.Solutions;

internal static class Ex02_FilterProjectSolution
{
    public static IEnumerable<T> Filter<T>(IEnumerable<T> source, Predicate<T> predicate)
    {
        foreach (T item in source)
        {
            if (predicate(item))
            {
                yield return item;
            }
        }
    }

    public static IEnumerable<TOut> Project<TIn, TOut>(IEnumerable<TIn> source, Func<TIn, TOut> selector)
    {
        foreach (TIn item in source)
        {
            yield return selector(item);
        }
    }
}

internal static class Ex02_FilterProjectSolutionUsage
{
    public static void Run()
    {
        var numbers = new[] { 1, 2, 3, 4, 5 };
        IEnumerable<int> even = Ex02_FilterProjectSolution.Filter(numbers, n => n % 2 == 0);
        IEnumerable<string> labels = Ex02_FilterProjectSolution.Project(even, n => $"N{n}");
        Console.WriteLine($"Ex2: Filter/Project -> {string.Join(", ", labels)}");
    }
}
