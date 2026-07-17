using System.Text;

namespace IO.LiveStreamReaderWriter;

class Program
{
    private static void Main()
    {
        Console.WriteLine("Please select mode: reader or writer");
        Console.Write("> ");
        string mode = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        if (mode != "reader" && mode != "writer")
        {
            Console.WriteLine("Invalid mode. Use 'reader' or 'writer'.");
            return;
        }

        string defaultPath = Path.Combine(AppContext.BaseDirectory, "data", "live-stream.log");
        Console.WriteLine("Enter file path (press Enter for default):");
        Console.WriteLine(defaultPath);
        Console.Write("> ");
        string inputPath = Console.ReadLine() ?? "";
        string filePath = string.IsNullOrWhiteSpace(inputPath) ? defaultPath : inputPath.Trim();

        try
        {
            string? dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(dir))
                Directory.CreateDirectory(dir);

            if (mode == "writer")
            {
                RunWriter(filePath);
            }
            else
            {
                RunReader(filePath);
            }
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("I/O error: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine("Access error: " + ex.Message);
        }
    }

    private static void RunWriter(string filePath)
    {
        Console.WriteLine("Writer mode.");
        Console.WriteLine("Select flush strategy:");
        Console.WriteLine("1 - flush OS bound");
        Console.WriteLine("2 - flush-to-disk force OS bound");
        Console.WriteLine("3 - manual flush (/flush or /flushdisk)");
        Console.Write("> ");
        string flushChoice = (Console.ReadLine() ?? "").Trim();

        FileStream? fs = null;
        StreamWriter? writer = null;
        try
        {
            fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
            fs.Seek(0, SeekOrigin.End);
            writer = new StreamWriter(fs, Encoding.UTF8);

            Console.WriteLine("Type text and press Enter.");
            Console.WriteLine("Commands: /exit, /flush, /flushdisk");

            while (true)
            {
                Console.Write("writer> ");
                string? line = Console.ReadLine();
                if (line == null)
                    continue;

                string cmd = line.Trim().ToLowerInvariant();
                if (cmd == "/exit")
                    break;

                if (cmd == "/flush")
                {
                    writer.Flush();
                    Console.WriteLine("[flushed]");
                    continue;
                }

                if (cmd == "/flushdisk")
                {
                    writer.Flush();
                    fs.Flush(true);
                    Console.WriteLine("[flushed-to-disk]");
                    continue;
                }

                writer.WriteLine(line);

                if (flushChoice == "1")
                {
                    writer.Flush();
                }
                else if (flushChoice == "2")
                {
                    writer.Flush();
                    fs.Flush(true);
                }
            }

            writer.Flush();
            fs.Flush();
        }
        finally
        {
            if (writer != null)
                writer.Dispose();
            else if (fs != null)
                fs.Dispose();
        }
    }

    private static void RunReader(string filePath)
    {
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "");
        }

        Console.WriteLine("Reader mode.");
        Console.WriteLine("Listening for new lines. Press Ctrl+C to stop.");

        FileStream? fs = null;
        StreamReader? reader = null;
        try
        {
            fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            reader = new StreamReader(fs, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024,
                leaveOpen: true);

            while (true)
            {
                string? line = reader.ReadLine();
                if (line != null)
                {
                    Console.WriteLine("[new] " + line);
                }
                else
                {
                    Thread.Sleep(300);
                    long position = fs.Position;
                    reader.DiscardBufferedData();
                    fs.Seek(position, SeekOrigin.Begin);
                }
            }
        }
        finally
        {
            if (reader != null)
                reader.Dispose();
            if (fs != null)
                fs.Dispose();
        }
    }
}