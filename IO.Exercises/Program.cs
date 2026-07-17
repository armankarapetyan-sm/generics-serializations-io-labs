using IO.Exercises.Solutions;

namespace IO.Exercises;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Solutions");
        DailyReportArchiver.Run();
        InboxScanner.Run();
        PartialBinaryDownloader.Run();
        Utf8LogProcessor.Run();
    }
}