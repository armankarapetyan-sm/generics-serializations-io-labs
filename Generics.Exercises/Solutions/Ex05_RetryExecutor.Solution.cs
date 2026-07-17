namespace Generics.Exercises.Solutions;

internal sealed class Ex05_RetryResultSolution<T>
{
    public bool Success { get; init; }
    public T? Value { get; init; }
    public Exception? Error { get; init; }
    public int Attempts { get; init; }
}

internal static class Ex05_RetryExecutorSolution
{
    public static Ex05_RetryResultSolution<T> Execute<T>(
        Func<T> operation,
        int maxAttempts,
        Func<Exception, bool>? shouldRetry = null)
    {
        if (maxAttempts <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxAttempts));
        }

        shouldRetry ??= static _ => true;

        var attempt = 0;
        Exception? lastError = null;

        while (attempt < maxAttempts)
        {
            attempt++;
            try
            {
                T value = operation();
                return new Ex05_RetryResultSolution<T>
                {
                    Success = true,
                    Value = value,
                    Attempts = attempt
                };
            }
            catch (Exception ex)
            {
                lastError = ex;
                if (attempt < maxAttempts && shouldRetry(ex))
                {
                    continue;
                }

                return new Ex05_RetryResultSolution<T>
                {
                    Success = false,
                    Error = ex,
                    Attempts = attempt
                };
            }
        }

        return new Ex05_RetryResultSolution<T>
        {
            Success = false,
            Error = lastError,
            Attempts = attempt
        };
    }
}

internal static class Ex05_RetryExecutorSolutionUsage
{
    public static void Run()
    {
        int tries = 0;
        var result = Ex05_RetryExecutorSolution.Execute(
            operation: () =>
            {
                tries++;
                if (tries < 3)
                {
                    throw new InvalidOperationException("temporary failure");
                }

                return 200;
            },
            maxAttempts: 5);

        Console.WriteLine($"Ex6: Retry success={result.Success}, attempts={result.Attempts}, value={result.Value}");

        
    }
}