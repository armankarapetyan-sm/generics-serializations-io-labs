namespace Generics.TypedCache;

internal sealed class CacheEntry<TValue>
{
    public CacheEntry(TValue value, DateTime expiresAt)
    {
        Value = value;
        ExpiresAt = expiresAt;
    }

    public TValue Value { get; }
    public DateTime ExpiresAt { get; }

    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAt;
}
