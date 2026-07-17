namespace IO.FileChangeWatcher;

class Program
{
    private const string ExampleArgument = "--example";
    private static int _eventCount;

    private static void Main(string[] args)
    {
        string watchPath = ResolveWatchPath(args);
        bool runExample = HasArgument(args, ExampleArgument);

        if (!Directory.Exists(watchPath))
            Directory.CreateDirectory(watchPath);

        Console.WriteLine("File Change Watcher Dashboard");
        Console.WriteLine("Watching: " + watchPath);
        Console.WriteLine("Include subdirectories: true");
        Console.WriteLine("Press Q to quit.");
        Console.WriteLine();

        FileSystemWatcher? watcher = null;
        Timer? exampleTimer = null;
        try
        {
            watcher = BuildWatcher(watchPath);
            watcher.EnableRaisingEvents = true;

            if (runExample)
            {
                Console.WriteLine("Example mode is ON: generating sample events...");
                exampleTimer = StartExampleEventGenerator(watchPath);
            }

            WaitForQuit();
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("I/O error: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine("Access error: " + ex.Message);
        }
        finally
        {
            if (exampleTimer != null)
                exampleTimer.Dispose();
            if (watcher != null)
                watcher.Dispose();
        }
    }

    private static string ResolveWatchPath(string[] args)
    {
        if (args.Length == 0 || HasArgument(args, ExampleArgument))
        {
            return Path.Combine(AppContext.BaseDirectory, "data", "watch");
        }

        return args[0];
    }

    private static bool HasArgument(string[] args, string token)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if (string.Equals(args[i], token, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static FileSystemWatcher BuildWatcher(string watchPath)
    {
        FileSystemWatcher watcher = new FileSystemWatcher(watchPath);
        watcher.IncludeSubdirectories = true;
        watcher.NotifyFilter = NotifyFilters.FileName
                               | NotifyFilters.DirectoryName
                               | NotifyFilters.LastWrite
                               | NotifyFilters.CreationTime
                               | NotifyFilters.Size;
        watcher.Filter = "*.*";

        watcher.Created += OnCreated;
        watcher.Changed += OnChanged;
        watcher.Deleted += OnDeleted;
        watcher.Renamed += OnRenamed;
        watcher.Error += OnError;
        return watcher;
    }

    private static void WaitForQuit()
    {
        if (Console.IsInputRedirected)
        {
            while (true)
            {
                string? line = Console.ReadLine();
                if (line == null)
                    break;

                if (line.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Stopping watcher...");
                    break;
                }
            }

            return;
        }

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Q)
            {
                Console.WriteLine();
                Console.WriteLine("Stopping watcher...");
                break;
            }
        }
    }

    private static void OnCreated(object sender, FileSystemEventArgs e)
    {
        PrintEvent("CREATED", e.FullPath, null);
    }

    private static void OnChanged(object sender, FileSystemEventArgs e)
    {
        PrintEvent("CHANGED", e.FullPath, null);
    }

    private static void OnDeleted(object sender, FileSystemEventArgs e)
    {
        PrintEvent("DELETED", e.FullPath, null);
    }

    private static void OnRenamed(object sender, RenamedEventArgs e)
    {
        PrintEvent("RENAMED", e.FullPath, e.OldFullPath);
    }

    private static void OnError(object sender, ErrorEventArgs e)
    {
        string message = e.GetException() == null ? "Unknown watcher error." : e.GetException()!.Message;
        PrintEvent("ERROR", message, null);
    }

    private static void PrintEvent(string eventType, string path, string? oldPath)
    {
        _eventCount++;
        string now = DateTime.Now.ToString("HH:mm:ss.fff");
        if (oldPath == null)
        {
            Console.WriteLine(
                "[" + now + "] #" + _eventCount.ToString().PadLeft(4) + " " +
                eventType.PadRight(7) + " " + path);
        }
        else
        {
            Console.WriteLine(
                "[" + now + "] #" + _eventCount.ToString().PadLeft(4) + " " +
                eventType.PadRight(7) + " " + oldPath + " -> " + path);
        }
    }

    private static Timer StartExampleEventGenerator(string watchPath)
    {
        string targetFile = Path.Combine(watchPath, "example.txt");
        string renamedFile = Path.Combine(watchPath, "example-renamed.txt");
        int step = 0;

        Timer timer = new Timer(
            callback: _ =>
            {
                try
                {
                    step++;
                    if (step == 1)
                    {
                        File.WriteAllText(targetFile, "Hello watcher");
                    }
                    else if (step == 2)
                    {
                        File.AppendAllText(targetFile, Environment.NewLine + "Updated content");
                    }
                    else if (step == 3)
                    {
                        if (File.Exists(renamedFile))
                            File.Delete(renamedFile);
                        File.Move(targetFile, renamedFile);
                    }
                    else if (step == 4)
                    {
                        if (File.Exists(renamedFile))
                            File.Delete(renamedFile);
                    }
                }
                catch (IOException ex)
                {
                    PrintEvent("ERROR", "Example I/O: " + ex.Message, null);
                }
                catch (UnauthorizedAccessException ex)
                {
                    PrintEvent("ERROR", "Example access: " + ex.Message, null);
                }
            },
            state: null,
            dueTime: TimeSpan.FromSeconds(1),
            period: TimeSpan.FromSeconds(1));

        return timer;
    }
}