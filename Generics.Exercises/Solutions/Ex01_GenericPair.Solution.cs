namespace Generics.Exercises.Solutions;

internal sealed class Ex01_GenericPairSolution<TLeft, TRight>
{
    public Ex01_GenericPairSolution(TLeft left, TRight right)
    {
        Left = left;
        Right = right;
    }

    public TLeft Left { get; }
    public TRight Right { get; }

    public Ex01_GenericPairSolution<TRight, TLeft> SwapSides()
        => new(Right, Left);
}

internal static class Ex01_GenericPairSolutionUsage
{
    public static void Run()
    {
        var pair = new Ex01_GenericPairSolution<int, string>(7, "seven");
        var swapped = pair.SwapSides();
        Console.WriteLine($"Ex1: Pair=({pair.Left}, {pair.Right}) -> Swapped=({swapped.Left}, {swapped.Right})");
    }
}
