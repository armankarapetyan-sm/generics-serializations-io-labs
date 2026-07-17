using System.Text;

namespace IO.FileBasics;

class Program
{
    private static void Main()
    {
        string dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dataDir);

        string textPath = Path.Combine(dataDir, "report.txt");
        string binaryPath = Path.Combine(dataDir, "payload.bin");
        string createdPath = Path.Combine(dataDir, "created-with-file-create.txt");

        File.WriteAllText(textPath, "Line 1: File basics demo" + Environment.NewLine + "Line 2: Created with WriteAllText");
        string fullText = File.ReadAllText(textPath);
        Console.WriteLine("ReadAllText output:");
        Console.WriteLine(fullText);

        byte[] bytes = { 1, 2, 3, 4, 5 };
        File.WriteAllBytes(binaryPath, bytes);
        byte[] loadedBytes = File.ReadAllBytes(binaryPath);
        Console.WriteLine("ReadAllBytes length: " + loadedBytes.Length);

        if (File.Exists(textPath))
        {
            Console.WriteLine("Exists check: report.txt is present.");
        }

        FileStream? createdStream = null;
        try
        {
            createdStream = File.Create(createdPath);
            byte[] createdBytes = Encoding.UTF8.GetBytes("Created via File.Create + manual Dispose");
            createdStream.Write(createdBytes, 0, createdBytes.Length);
            createdStream.Flush();
        }
        finally
        {
            if (createdStream != null)
                createdStream.Dispose();
        }

        if (Directory.Exists(dataDir))
        {
            Console.WriteLine("Files in data directory:");
            foreach (string file in Directory.EnumerateFiles(dataDir))
            {
                Console.WriteLine("- " + Path.GetFileName(file));
            }
        }
    }
}