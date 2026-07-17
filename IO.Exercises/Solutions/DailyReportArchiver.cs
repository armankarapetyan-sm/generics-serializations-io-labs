namespace IO.Exercises.Solutions;

public class DailyReportArchiver
{
    public static void Run()
    {
        string baseDir = Path.Combine(AppContext.BaseDirectory, "exercise-data");
        string reportsDir = Path.Combine(baseDir, "reports");
        string reportPath = Path.Combine(reportsDir, "daily-report.txt");

        try
        {
            Directory.CreateDirectory(reportsDir);

            string reportContent =
                "Daily Team Report" + Environment.NewLine +
                "Date: 2026-07-09" + Environment.NewLine +
                "Completed: File I/O exercise implementation" + Environment.NewLine +
                "Issues: None";

            File.WriteAllText(reportPath, reportContent);
            string restoredContent = File.ReadAllText(reportPath);

            bool isMatch = string.Equals(reportContent, restoredContent, StringComparison.Ordinal);

            Console.WriteLine("Report path: " + reportPath);
            Console.WriteLine(isMatch ? "Saved OK" : "Saved MISMATCH");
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
}