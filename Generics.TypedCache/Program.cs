namespace Generics.TypedCache;

class Program
{
    static void Main(string[] args)
    {
        var profileCache = new TypedCache<string, CustomerProfile>(TimeSpan.FromSeconds(2));
        var anna = new CustomerProfile("C-100", "Anna", "Gold");
        profileCache.Set("C-100", anna);
        Console.WriteLine($"  Stored profile: {anna.Name}, tier={anna.Tier}");
        Console.WriteLine();
        Console.WriteLine("Read back with TryGet (same instances):");
        profileCache.TryGet("C-100", out CustomerProfile cachedProfile);
        Console.WriteLine($"  Profile cache hit: {ReferenceEquals(anna, cachedProfile)}");
        if (profileCache.TryGetEntry("C-100", out CacheEntry<CustomerProfile>? profileEntry))
        {
            Console.WriteLine($"  Profile entry expires at: {profileEntry!.ExpiresAt:HH:mm:ss}");
        }
        Console.WriteLine();
        Console.WriteLine("After TTL expires (2s):");
        Thread.Sleep(2100);
        bool profileStillCached = profileCache.TryGet("C-100", out CustomerProfile _);
        Console.WriteLine($"  Profile still cached: {profileStillCached}");
        var annaRefreshed = new CustomerProfile("C-100", "Anna", "Platinum");
        profileCache.Set("C-100", annaRefreshed);
        Console.WriteLine($"  Stored refreshed profile: tier={annaRefreshed.Tier}");
        Console.WriteLine($"  New instance (not same as first): {!ReferenceEquals(anna, annaRefreshed)}");
    }
}

internal sealed class CustomerProfile
{
    public CustomerProfile(string id, string name, string tier)
    {
        Id = id;
        Name = name;
        Tier = tier;
    }

    public string Id { get; }
    public string Name { get; }
    public string Tier { get; }
}