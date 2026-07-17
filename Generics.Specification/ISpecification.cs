namespace Generics.Specification;

internal interface ISpecification<T>
{
    bool IsSatisfiedBy(T candidate);
}

internal sealed class PredicateSpecification<T> : ISpecification<T>
{
    private readonly Func<T, bool> _predicate;

    public PredicateSpecification(Func<T, bool> predicate) => _predicate = predicate;

    public bool IsSatisfiedBy(T candidate) => _predicate(candidate);
}

internal sealed class AndSpecification<T> : ISpecification<T>
{
    private readonly ISpecification<T> _left;
    private readonly ISpecification<T> _right;

    public AndSpecification(ISpecification<T> left, ISpecification<T> right)
    {
        _left = left;
        _right = right;
    }

    public bool IsSatisfiedBy(T candidate)
        => _left.IsSatisfiedBy(candidate) && _right.IsSatisfiedBy(candidate);
}

internal sealed class OrSpecification<T> : ISpecification<T>
{
    private readonly ISpecification<T> _left;
    private readonly ISpecification<T> _right;

    public OrSpecification(ISpecification<T> left, ISpecification<T> right)
    {
        _left = left;
        _right = right;
    }

    public bool IsSatisfiedBy(T candidate)
        => _left.IsSatisfiedBy(candidate) || _right.IsSatisfiedBy(candidate);
}

internal sealed class NotSpecification<T> : ISpecification<T>
{
    private readonly ISpecification<T> _inner;

    public NotSpecification(ISpecification<T> inner) => _inner = inner;

    public bool IsSatisfiedBy(T candidate) => !_inner.IsSatisfiedBy(candidate);
}

internal sealed class PropertyInRangeSpecification<TEntity, TProperty> : ISpecification<TEntity>
    where TProperty : IComparable<TProperty>
{
    private readonly Func<TEntity, TProperty> _selector;
    private readonly TProperty _min;
    private readonly TProperty _max;

    public PropertyInRangeSpecification(
        Func<TEntity, TProperty> selector,
        TProperty min,
        TProperty max)
    {
        _selector = selector;
        _min = min;
        _max = max;
    }

    public bool IsSatisfiedBy(TEntity candidate)
    {
        TProperty value = _selector(candidate);
        return value.CompareTo(_min) >= 0 && value.CompareTo(_max) <= 0;
    }
}

internal sealed class PropertyContainsSpecification<TEntity> : ISpecification<TEntity>
{
    private readonly Func<TEntity, string> _selector;
    private readonly string _text;

    public PropertyContainsSpecification(Func<TEntity, string> selector, string text)
    {
        _selector = selector;
        _text = text;
    }

    public bool IsSatisfiedBy(TEntity candidate)
        => _selector(candidate).Contains(_text, StringComparison.OrdinalIgnoreCase);
}

internal sealed class HasAnySpecification<TEntity, TItem> : ISpecification<TEntity>
{
    private readonly Func<TEntity, IEnumerable<TItem>> _selector;
    private readonly ISpecification<TItem> _itemSpecification;

    public HasAnySpecification(
        Func<TEntity, IEnumerable<TItem>> selector,
        ISpecification<TItem> itemSpecification)
    {
        _selector = selector;
        _itemSpecification = itemSpecification;
    }

    public bool IsSatisfiedBy(TEntity candidate)
        => _selector(candidate).Any(_itemSpecification.IsSatisfiedBy);
}

internal sealed class HasAllSpecification<TEntity, TItem> : ISpecification<TEntity>
{
    private readonly Func<TEntity, IEnumerable<TItem>> _selector;
    private readonly ISpecification<TItem> _itemSpecification;

    public HasAllSpecification(
        Func<TEntity, IEnumerable<TItem>> selector,
        ISpecification<TItem> itemSpecification)
    {
        _selector = selector;
        _itemSpecification = itemSpecification;
    }

    public bool IsSatisfiedBy(TEntity candidate)
    {
        List<TItem> items = _selector(candidate).ToList();
        return items.Count > 0 && items.All(_itemSpecification.IsSatisfiedBy);
    }
}

internal static class Specification
{
    public static ISpecification<T> Create<T>(Func<T, bool> predicate)
        => new PredicateSpecification<T>(predicate);

    public static ISpecification<T> AllOf<T>(params ISpecification<T>[] specifications)
    {
        if (specifications.Length == 0)
        {
            throw new ArgumentException("At least one specification is required.", nameof(specifications));
        }

        ISpecification<T> combined = specifications[0];
        for (int i = 1; i < specifications.Length; i++)
        {
            combined = combined.And(specifications[i]);
        }

        return combined;
    }

    public static ISpecification<T> AnyOf<T>(params ISpecification<T>[] specifications)
    {
        if (specifications.Length == 0)
        {
            throw new ArgumentException("At least one specification is required.", nameof(specifications));
        }

        ISpecification<T> combined = specifications[0];
        for (int i = 1; i < specifications.Length; i++)
        {
            combined = combined.Or(specifications[i]);
        }

        return combined;
    }
}

internal static class SpecificationExtensions
{
    public static ISpecification<T> And<T>(this ISpecification<T> left, ISpecification<T> right)
        => new AndSpecification<T>(left, right);

    public static ISpecification<T> Or<T>(this ISpecification<T> left, ISpecification<T> right)
        => new OrSpecification<T>(left, right);

    public static ISpecification<T> Not<T>(this ISpecification<T> specification)
        => new NotSpecification<T>(specification);

    public static IEnumerable<T> Where<T>(this IEnumerable<T> source, ISpecification<T> specification)
    {
        foreach (T item in source)
        {
            if (specification.IsSatisfiedBy(item))
            {
                yield return item;
            }
        }
    }

    public static bool Any<T>(this IEnumerable<T> source, ISpecification<T> specification)
        => source.Any(specification.IsSatisfiedBy);

    public static bool All<T>(this IEnumerable<T> source, ISpecification<T> specification)
        => source.All(specification.IsSatisfiedBy);

    public static T? FirstOrDefault<T>(this IEnumerable<T> source, ISpecification<T> specification)
        => source.FirstOrDefault(specification.IsSatisfiedBy);

    public static int Count<T>(this IEnumerable<T> source, ISpecification<T> specification)
        => source.Count(specification.IsSatisfiedBy);
}