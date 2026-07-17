namespace Generics.Exercises.Solutions;

internal sealed class Ex04_TopNBufferSolution<T>
{
    private readonly T[] _items;
    private readonly IComparer<T> _comparer;
    private int _count;

    public Ex04_TopNBufferSolution(int capacity, IComparer<T>? comparer = null)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be positive.");
        }

        _items = new T[capacity];
        _comparer = comparer ?? Comparer<T>.Default;
    }

    public void Add(T value)
    {
        if (_count < _items.Length)
        {
            InsertDescending(value);
            _count++;
            return;
        }

        if (_comparer.Compare(value, _items[_count - 1]) <= 0)
        {
            return;
        }

        InsertDescending(value);
    }

    public IEnumerable<T> Snapshot()
    {
        for (var i = 0; i < _count; i++)
        {
            yield return _items[i];
        }
    }

    private void InsertDescending(T value)
    {
        var insertIndex = 0;
        while (insertIndex < _count && _comparer.Compare(value, _items[insertIndex]) <= 0)
        {
            insertIndex++;
        }

        for (var i = Math.Min(_count, _items.Length - 1); i > insertIndex; i--)
        {
            _items[i] = _items[i - 1];
        }

        _items[insertIndex] = value;
    }
}

internal static class Ex04_TopNBufferSolutionUsage
{
    public static void Run()
    {
        var top3 = new Ex04_TopNBufferSolution<int>(3);
        foreach (int value in new[] { 5, 1, 9, 3, 7, 2 })
        {
            top3.Add(value);
        }

        Console.WriteLine($"Ex5: Top3 = {string.Join(", ", top3.Snapshot())}");
    }
}
