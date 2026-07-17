using System.Text;

namespace IO.StreamsText;

class Program
{
    private static void Main()
    {
        string dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        string logPath = Path.Combine(dataDir, "stream-log.txt");

        StreamWriter? writer = null;
        try
        {
            writer = new StreamWriter(logPath, append: false, encoding: Encoding.UTF8);
            writer.AutoFlush = true;

            writer.WriteLine("Streams text demo started.");
            writer.WriteLine("Line with English text.");
            writer.WriteLine("Line with Cyrillic text: Привет");
        }
        finally
        {
            if (writer != null)
                writer.Dispose();
        }

        Console.WriteLine("Line-by-line read:");
        StreamReader? reader = null;
        try
        {
            reader = new StreamReader(logPath, Encoding.UTF8);
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
        finally
        {
            if (reader != null)
                reader.Dispose();
        }
    }
}