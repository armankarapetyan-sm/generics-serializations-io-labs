using System.Text;

namespace IO.Exercises.Solutions;

public class Utf8LogProcessor
{
    public static void Run()
    {
        string baseDir = Path.Combine(AppContext.BaseDirectory, "exercise-data");
        string logPath = Path.Combine(baseDir, "service.log");

        StreamWriter? writer = null;
        StreamReader? reader = null;

        try
        {
            Directory.CreateDirectory(baseDir);

            writer = new StreamWriter(logPath, append: false, encoding: Encoding.UTF8);
            writer.WriteLine("INFO: Service started");
            writer.WriteLine("ERROR: Failed to connect database");
            writer.WriteLine("INFO: Обработка запроса начата");
            writer.WriteLine("ERROR: Timeout while calling API");
            writer.WriteLine("INFO: Service stopped");
            writer.Flush();
            writer.Dispose();
            writer = null;

            int errorCount = 0;
            reader = new StreamReader(logPath, Encoding.UTF8);

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Contains("ERROR", StringComparison.Ordinal))
                    errorCount++;
            }

            Console.WriteLine("Log path: " + logPath);
            Console.WriteLine("ERROR lines: " + errorCount);
            Console.WriteLine("Expected ERROR lines: 2");
            Console.WriteLine(errorCount == 2 ? "PASS" : "FAIL");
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
            if (reader != null)
                reader.Dispose();

            if (writer != null)
                writer.Dispose();
        }
    }
}