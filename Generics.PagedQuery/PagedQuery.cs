namespace Generics.PagedQuery;

internal sealed class PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> items, int page, int pageSize, int totalCount)
    {
        Items = items;
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    public IReadOnlyList<T> Items { get; }
    public int Page { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

internal class QueryOptions<T>
{
    public Func<T, bool>? Filter { get; init; }
    public bool Descending { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

internal sealed class QueryOptions<T, TKey> : QueryOptions<T> where TKey : IComparable<TKey>
{
    public Func<T, TKey>? OrderBy { get; init; }
}

internal static class QueryExecutor
{
    public static PagedResult<T> Execute<T>(IEnumerable<T> source, QueryOptions<T> options)
    {
        IReadOnlyList<T> filtered = Materialize(Filter(source, options.Filter));
        return Paginate(filtered, options.Page, options.PageSize);
    }

    public static PagedResult<T> Execute<T, TKey>(IEnumerable<T> source, QueryOptions<T, TKey> options)
        where TKey : IComparable<TKey>
    {
        IReadOnlyList<T> filtered = Materialize(Filter(source, options.Filter));

        if (options.OrderBy is not null)
        {
            filtered = Sort(filtered, options.OrderBy, options.Descending);
        }

        return Paginate(filtered, options.Page, options.PageSize);
    }

    private static IEnumerable<T> Filter<T>(IEnumerable<T> source, Func<T, bool>? filter)
    {
        foreach (T item in source)
        {
            if (filter is null || filter(item))
            {
                yield return item;
            }
        }
    }

    private static IReadOnlyList<T> Materialize<T>(IEnumerable<T> source)
    {
        var items = new List<T>();
        foreach (T item in source)
        {
            items.Add(item);
        }

        return items;
    }

    private static IReadOnlyList<T> Sort<T, TKey>(IReadOnlyList<T> items, Func<T, TKey> orderBy, bool descending)
        where TKey : IComparable<TKey>
    {
        var array = new T[items.Count];
        for (int i = 0; i < items.Count; i++)
        {
            array[i] = items[i];
        }

        Array.Sort(array, (a, b) =>
        {
            TKey keyA = orderBy(a);
            TKey keyB = orderBy(b);
            int comparison = keyA.CompareTo(keyB);
            return descending ? -comparison : comparison;
        });

        return array;
    }

    private static PagedResult<T> Paginate<T>(IReadOnlyList<T> items, int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Max(1, pageSize);
        int skip = (page - 1) * pageSize;
        int totalCount = items.Count;

        var pageItems = new List<T>(Math.Min(pageSize, Math.Max(0, totalCount - skip)));
        for (int i = skip; i < items.Count && pageItems.Count < pageSize; i++)
        {
            pageItems.Add(items[i]);
        }

        return new PagedResult<T>(pageItems, page, pageSize, totalCount);
    }
}