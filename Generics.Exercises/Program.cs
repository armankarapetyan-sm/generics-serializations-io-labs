using Generics.Exercises.Solutions;

namespace Generics.Exercises;

class Program
{
    private static void Main()
    {
        PrintTitle("05 - Generics Exercises");
        Ex01_GenericPairSolutionUsage.Run();
        Ex02_FilterProjectSolutionUsage.Run();
        Ex03_ConstraintFactorySolutionUsage.Run();
        Ex04_TopNBufferSolutionUsage.Run();
        Ex05_RetryExecutorSolutionUsage.Run();
    }

    private static void PrintTitle(string text)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 60));
        Console.WriteLine(text);
        Console.WriteLine(new string('=', 60));
    }
}
