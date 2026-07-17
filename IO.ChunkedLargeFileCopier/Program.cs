namespace IO.ChunkedLargeFileCopier;

class Program
{
    private const string Example1GbArgument = "--example-1gb";
    private const int DefaultBufferSizeBytes = 4 * 1024 * 1024; // 4 MB
    private const long ProgressUpdateEveryBytes = 16L * 1024L * 1024L; // 16 MB
    private const long OneGbBytes = 1024L * 1024L * 1024L;

    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return 1;
        }

        string sourcePath;
        string destinationPath;
        int bufferSize;

        if (string.Equals(args[0], Example1GbArgument, StringComparison.OrdinalIgnoreCase))
        {
            string dataDir = Path.Combine(AppContext.BaseDirectory, "data");
            Directory.CreateDirectory(dataDir);

            sourcePath = Path.Combine(dataDir, "example-empty-1gb.bin");
            destinationPath = Path.Combine(dataDir, "example-empty-1gb.copy.bin");
            bufferSize = ParseBufferSizeOrDefault(args, 1);

            CreateEmptyFile(sourcePath, OneGbBytes);
            Console.WriteLine("Created empty source file: " + sourcePath);
            Console.WriteLine("Source size: " + OneGbBytes + " bytes");
            Console.WriteLine("Destination: " + destinationPath);
        }
        else
        {
            if (args.Length < 2)
            {
                PrintUsage();
                return 1;
            }

            sourcePath = args[0];
            destinationPath = args[1];
            bufferSize = ParseBufferSizeOrDefault(args, 2);
        }

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine("Source file not found: " + sourcePath);
            return 2;
        }

        if (bufferSize < 4 * 1024)
        {
            Console.Error.WriteLine("Buffer too small. Use >= 4096 bytes.");
            return 3;
        }

        try
        {
            CopyReport report = ChunkedCopier.Copy(sourcePath, destinationPath, bufferSize, ProgressUpdateEveryBytes);
            PrintFinalReport(report);
            return report.Success ? 0 : 4;
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("I/O error: " + ex.Message);
            return 5;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine("Access error: " + ex.Message);
            return 6;
        }
    }

    private static int ParseBufferSizeOrDefault(string[] args, int bufferIndex)
    {
        if (args.Length <= bufferIndex)
            return DefaultBufferSizeBytes;

        int parsed;
        if (!int.TryParse(args[bufferIndex], out parsed))
            return DefaultBufferSizeBytes;

        return parsed;
    }

    private static void CreateEmptyFile(string path, long bytes)
    {
        FileStream? fs = null;
        try
        {
            fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
            fs.SetLength(bytes);
            fs.Flush(true);
        }
        finally
        {
            if (fs != null)
                fs.Dispose();
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine(
            "  dotnet run --project \"13.ChunkedLargeFileCopier\" -- <source> <destination> [bufferBytes]");
        Console.WriteLine("  dotnet run --project \"13.ChunkedLargeFileCopier\" -- --example-1gb [bufferBytes]");
        Console.WriteLine();
        Console.WriteLine("Example:");
        Console.WriteLine(
            "  dotnet run --project \"13.ChunkedLargeFileCopier\" -- \"data/large.bin\" \"data/large.copy.bin\" 4194304");
        Console.WriteLine("  dotnet run --project \"13.ChunkedLargeFileCopier\" -- --example-1gb 4194304");
    }

    private static void PrintFinalReport(CopyReport report)
    {
        Console.WriteLine();
        Console.WriteLine("Copy finished.");
        Console.WriteLine("Source bytes: " + report.TotalBytes);
        Console.WriteLine("Copied bytes: " + report.CopiedBytes);
        Console.WriteLine("Elapsed: " + report.Elapsed.TotalSeconds.ToString("0.00") + " s");
        Console.WriteLine("Average speed: " + report.AverageSpeedMbps.ToString("0.00") + " MB/s");
        Console.WriteLine("Result: " + (report.Success ? "PASS" : "FAIL"));
    }
}

internal static class ChunkedCopier
{
    public static CopyReport Copy(string sourcePath, string destinationPath, int bufferSize, long progressEveryBytes)
    {
        FileStream? input = null;
        FileStream? output = null;

        long totalBytes = new FileInfo(sourcePath).Length;
        long copiedBytes = 0;
        long nextProgressMark = progressEveryBytes;
        long lastPrintedBytes = 0;
        byte[] buffer = new byte[bufferSize];
        DateTime startUtc = DateTime.UtcNow;

        try
        {
            input = new FileStream(
                sourcePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize,
                FileOptions.SequentialScan);

            output = new FileStream(
                destinationPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize,
                FileOptions.None);

            int read;
            while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                output.Write(buffer, 0, read);
                copiedBytes += read;

                if (copiedBytes >= nextProgressMark || copiedBytes == totalBytes)
                {
                    if (copiedBytes != lastPrintedBytes)
                    {
                        PrintProgress(copiedBytes, totalBytes, startUtc);
                        lastPrintedBytes = copiedBytes;
                    }

                    long completedMarks = copiedBytes / progressEveryBytes;
                    nextProgressMark = (completedMarks + 1) * progressEveryBytes;
                }
            }

            output.Flush();
        }
        finally
        {
            if (output != null)
                output.Dispose();

            if (input != null)
                input.Dispose();
        }

        TimeSpan elapsed = DateTime.UtcNow - startUtc;
        bool success = VerifyLength(sourcePath, destinationPath);
        double avgSpeed = CalculateMbps(copiedBytes, elapsed);
        return new CopyReport(totalBytes, copiedBytes, elapsed, avgSpeed, success);
    }

    private static void PrintProgress(long copiedBytes, long totalBytes, DateTime startUtc)
    {
        TimeSpan elapsed = DateTime.UtcNow - startUtc;
        double percent = totalBytes == 0 ? 100 : copiedBytes * 100.0 / totalBytes;
        double speedMbps = CalculateMbps(copiedBytes, elapsed);

        string etaText;
        if (speedMbps <= 0.0001 || copiedBytes == 0 || totalBytes == 0)
        {
            etaText = "ETA: --";
        }
        else
        {
            double remainingBytes = totalBytes - copiedBytes;
            double remainingSeconds = remainingBytes / (speedMbps * 1024.0 * 1024.0);
            etaText = "ETA: " + TimeSpan.FromSeconds(remainingSeconds).ToString(@"hh\:mm\:ss");
        }

        Console.WriteLine(
            "[" + percent.ToString("0.00").PadLeft(6) + "%] " +
            copiedBytes + "/" + totalBytes + " bytes | " +
            speedMbps.ToString("0.00").PadLeft(8) + " MB/s | " +
            etaText);
    }

    private static bool VerifyLength(string sourcePath, string destinationPath)
    {
        long src = new FileInfo(sourcePath).Length;
        long dst = new FileInfo(destinationPath).Length;
        return src == dst;
    }

    private static double CalculateMbps(long bytes, TimeSpan elapsed)
    {
        if (elapsed.TotalSeconds <= 0.0001)
            return 0;

        return bytes / 1024.0 / 1024.0 / elapsed.TotalSeconds;
    }
}

internal sealed class CopyReport
{
    public CopyReport(long totalBytes, long copiedBytes, TimeSpan elapsed, double averageSpeedMbps, bool success)
    {
        TotalBytes = totalBytes;
        CopiedBytes = copiedBytes;
        Elapsed = elapsed;
        AverageSpeedMbps = averageSpeedMbps;
        Success = success;
    }

    public long TotalBytes { get; }
    public long CopiedBytes { get; }
    public TimeSpan Elapsed { get; }
    public double AverageSpeedMbps { get; }
    public bool Success { get; }
}