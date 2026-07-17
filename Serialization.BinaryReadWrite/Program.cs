using System.Text;

namespace Serialization.BinaryReadWrite;

class Program
{
    static void Main(string[] args)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "data", "checkpoint.bin");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        FileStream fsWrite = new FileStream(path, FileMode.Create, FileAccess.Write);
        BinaryWriter bw = new BinaryWriter(fsWrite, Encoding.UTF8);
        bw.Write(1); // version
        bw.Write("ACTIVE"); // status
        bw.Write(42); // userId
        bw.Write(98.7); // score
        bw.Dispose();

        FileStream fsRead = new FileStream(path, FileMode.Open, FileAccess.Read);
        BinaryReader br = new BinaryReader(fsRead, Encoding.UTF8);
        int version = br.ReadInt32();
        string status = br.ReadString();
        int userId = br.ReadInt32();
        double score = br.ReadDouble();

        Console.WriteLine($"{version} | {userId} | {status} | {score}");
    }
}