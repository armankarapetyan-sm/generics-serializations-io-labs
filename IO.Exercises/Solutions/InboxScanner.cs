namespace IO.Exercises.Solutions;

public class InboxScanner
{
    public static int Run()
    {
        string baseDir = Path.Combine(AppContext.BaseDirectory, "exercise-data");
        string inboxDir = Path.Combine(baseDir, "inbox");

        try
        {
            Directory.CreateDirectory(inboxDir);
            EnsureSampleFiles(inboxDir);

            string[] files = Directory.EnumerateFiles(inboxDir).ToArray();

            Console.WriteLine("Inbox path: " + inboxDir);
            Console.WriteLine("Files:");

            foreach (string filePath in files)
            {
                long size = new FileInfo(filePath).Length;
                Console.WriteLine("- " + Path.GetFileName(filePath) + " (" + size + " bytes)");
            }

            Console.WriteLine("Total files: " + files.Length);
            return 0;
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
    }

    private static void EnsureSampleFiles(string inboxDir)
    {
        string invoicePath = Path.Combine(inboxDir, "invoice-1001.txt");
        string notePath = Path.Combine(inboxDir, "note.txt");

        if (!File.Exists(invoicePath))
        {
            File.WriteAllText(invoicePath, "Invoice #1001" + Environment.NewLine + "Amount: 1200");
        }

        if (!File.Exists(notePath))
        {
            File.WriteAllText(notePath, "Reminder: upload receipts.");
        }
    }
}