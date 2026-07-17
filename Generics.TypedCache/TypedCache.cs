namespace Generics.TypedCache;

internal sealed class TypedCache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, CacheEntry<TValue>> _store = new();
    private readonly TimeSpan _defaultTtl;

    public TypedCache(TimeSpan defaultTtl)
    {
        _defaultTtl = defaultTtl;
    }

    public void Set(TKey key, TValue value)
    {
        _store[key] = new CacheEntry<TValue>(value, DateTime.UtcNow.Add(_defaultTtl));
    }

    public TValue GetOrAdd(TKey key, TValue value)
    {
        if (TryGetValidEntry(key, out CacheEntry<TValue>? entry))
        {
            return entry!.Value;
        }

        _store[key] = new CacheEntry<TValue>(value, DateTime.UtcNow.Add(_defaultTtl));
        return value;
    }

    public TValue GetOrAdd(TKey key, Func<TValue> factory)
    {
        if (TryGetValidEntry(key, out CacheEntry<TValue>? entry))
        {
            return entry!.Value;
        }

        TValue created = factory();
        _store[key] = new CacheEntry<TValue>(created, DateTime.UtcNow.Add(_defaultTtl));
        return created;
    }

    public TValue GetOrAdd(TKey key, Func<TKey, TValue> factory)
    {
        if (TryGetValidEntry(key, out CacheEntry<TValue>? entry))
        {
            return entry!.Value;
        }

        TValue created = factory(key);
        _store[key] = new CacheEntry<TValue>(created, DateTime.UtcNow.Add(_defaultTtl));
        return created;
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (TryGetValidEntry(key, out CacheEntry<TValue>? entry))
        {
            value = entry!.Value;
            return true;
        }

        value = default!;
        return false;
    }

    public bool TryGetEntry(TKey key, out CacheEntry<TValue>? entry)
    {
        return TryGetValidEntry(key, out entry);
    }

    public void Invalidate(TKey key)
    {
        _store.Remove(key);
    }

    private bool TryGetValidEntry(TKey key, out CacheEntry<TValue>? entry)
    {
        DateTime utcNow = DateTime.UtcNow;

        if (_store.TryGetValue(key, out CacheEntry<TValue>? existing) && !existing.IsExpired(utcNow))
        {
            entry = existing;
            return true;
        }

        if (existing is not null)
        {
            _store.Remove(key);
        }

        entry = null;
        return false;
    }
}