using System.Text;

namespace IO.Exercises.Solutions;

public class PartialBinaryDownloader
{
    public static int Run()
    {
        string baseDir = Path.Combine(AppContext.BaseDirectory, "exercise-data");
        string filePath = Path.Combine(baseDir, "download.bin");

        byte[] blockA = Encoding.UTF8.GetBytes("BLOCK-A");
        byte[] blockB = Encoding.UTF8.GetBytes("BLOCK-B");
        const int blockBOffset = 1024;

        FileStream? writeStream = null;
        FileStream? readStream = null;

        try
        {
            Directory.CreateDirectory(baseDir);

            writeStream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            
            writeStream.Seek(0, SeekOrigin.Begin);
            writeStream.Write(blockA, 0, blockA.Length);

            writeStream.Seek(blockBOffset, SeekOrigin.Begin);
            writeStream.Write(blockB, 0, blockB.Length);
            writeStream.Flush(true);
            writeStream.Dispose();
            writeStream = null;

            readStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            byte[] readA = new byte[blockA.Length];
            byte[] readB = new byte[blockB.Length];

            readStream.Seek(0, SeekOrigin.Begin);
            int readCountA = readStream.Read(readA, 0, readA.Length);

            readStream.Seek(blockBOffset, SeekOrigin.Begin);
            int readCountB = readStream.Read(readB, 0, readB.Length);

            bool okA = readCountA == blockA.Length && readA.SequenceEqual(blockA);
            bool okB = readCountB == blockB.Length && readB.SequenceEqual(blockB);

            Console.WriteLine("File path: " + filePath);
            Console.WriteLine("Block A OK: " + okA);
            Console.WriteLine("Block B OK: " + okB);
            Console.WriteLine("Overall: " + (okA && okB ? "PASS" : "FAIL"));

            return okA && okB ? 0 : 1;
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("I/O error: " + ex.Message);
            return 2;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine("Access error: " + ex.Message);
            return 3;
        }
        finally
        {
            if (readStream != null)
                readStream.Dispose();

            if (writeStream != null)
                writeStream.Dispose();
        }
    }
}