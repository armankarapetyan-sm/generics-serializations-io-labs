namespace Generics.Exercises.Solutions;

internal interface Ex03_IInitializableSolution
{
    void Initialize();
}

internal static class Ex03_ConstraintFactorySolution
{
    public static T CreateInitialized<T>() where T : class, Ex03_IInitializableSolution, new()
    {
        var instance = new T();
        instance.Initialize();
        return instance;
    }
}

internal sealed class Ex03_CacheClientSolution : Ex03_IInitializableSolution
{
    public bool IsInitialized { get; private set; }
    public void Initialize() => IsInitialized = true;
}

internal static class Ex03_ConstraintFactorySolutionUsage
{
    public static void Run()
    {
        var client = Ex03_ConstraintFactorySolution.CreateInitialized<Ex03_CacheClientSolution>();
        Console.WriteLine($"Ex3: Initialized={client.IsInitialized}");
    }
}
