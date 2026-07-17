using System.Text;

namespace IO.BinaryPacket;

class Program
{
    private const int FileVersion = 1;
    private const int PacketVersion = 1;
    private const string Magic = "PKT1";

    private static void Main()
    {
        string dataDir = Path.Combine(AppContext.BaseDirectory, "data", "packets");
        string packetPath = Path.Combine(dataDir, "packets.bin");
        Directory.CreateDirectory(dataDir);

        Packet[] packets = new[]
        {
            new Packet(1, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), 10, "HELLO"),
            new Packet(2, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), 20, "WORLD"),
            new Packet(3, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), 30, "FINAL")
        };

        try
        {
            RecordPackets(packetPath, packets);
            ReplayResult replay = ReplayAndVerify(packetPath);

            Console.WriteLine("Recorded packets: " + packets.Length);
            Console.WriteLine("Replayed packets: " + replay.ReplayedCount);
            Console.WriteLine("Checksum valid: " + replay.ChecksumValid);
            Console.WriteLine("Ordering valid: " + replay.OrderingValid);
            Console.WriteLine(replay.Success ? "PASS" : "FAIL");
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("I/O error: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine("Access error: " + ex.Message);
        }
        catch (InvalidDataException ex)
        {
            Console.Error.WriteLine("Data contract error: " + ex.Message);
        }
    }

    private static void RecordPackets(string path, Packet[] packets)
    {
        FileStream? fs = null;
        BinaryWriter? bw = null;
        try
        {
            fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
            bw = new BinaryWriter(fs, Encoding.UTF8);
            
            bw.Write(Magic);
            bw.Write(FileVersion);
            bw.Write(packets.Length);

            foreach (Packet packet in packets)
            {
                byte[] payloadBytes = Encoding.UTF8.GetBytes(packet.Payload);
                uint checksum = PacketChecksum.Compute(
                    PacketVersion,
                    packet.Sequence,
                    packet.UnixTimestamp,
                    packet.PacketType,
                    payloadBytes);
                
                bw.Write(PacketVersion);
                bw.Write(packet.Sequence);
                bw.Write(packet.UnixTimestamp);
                bw.Write(packet.PacketType);
                bw.Write(payloadBytes.Length);
                bw.Write(payloadBytes);
                bw.Write(checksum);
            }

            bw.Flush();
            fs.Flush(true);
        }
        finally
        {
            if (bw != null)
                bw.Dispose();
            else if (fs != null)
                fs.Dispose();
        }
    }

    private static ReplayResult ReplayAndVerify(string path)
    {
        FileStream? fs = null;
        BinaryReader? br = null;

        int replayedCount = 0;
        bool checksumValid = true;
        bool orderingValid = true;
        int expectedSequence = 1;

        try
        {
            fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            br = new BinaryReader(fs, Encoding.UTF8);

            string magic = br.ReadString();
            if (!string.Equals(magic, Magic, StringComparison.Ordinal))
                throw new InvalidDataException("Invalid file magic.");

            int fileVersion = br.ReadInt32();
            if (fileVersion != FileVersion)
                throw new InvalidDataException("Unsupported file version: " + fileVersion);

            int packetCount = br.ReadInt32();

            for (int i = 0; i < packetCount; i++)
            {
                int packetVersion = br.ReadInt32();
                if (packetVersion != PacketVersion)
                    throw new InvalidDataException("Unsupported packet version: " + packetVersion);

                int sequence = br.ReadInt32();
                long unixTs = br.ReadInt64();
                int packetType = br.ReadInt32();
                int payloadLength = br.ReadInt32();
                byte[] payloadBytes = br.ReadBytes(payloadLength);
                uint storedChecksum = br.ReadUInt32();

                uint computedChecksum = PacketChecksum.Compute(
                    packetVersion,
                    sequence,
                    unixTs,
                    packetType,
                    payloadBytes);

                if (computedChecksum != storedChecksum)
                    checksumValid = false;

                if (sequence != expectedSequence)
                    orderingValid = false;

                expectedSequence++;
                replayedCount++;
            }
        }
        finally
        {
            if (br != null)
                br.Dispose();
            else if (fs != null)
                fs.Dispose();
        }

        return new ReplayResult(
            replayedCount,
            checksumValid,
            orderingValid,
            replayedCount > 0 && checksumValid && orderingValid);
    }
}

internal sealed class Packet
{
    public Packet(int sequence, long unixTimestamp, int packetType, string payload)
    {
        Sequence = sequence;
        UnixTimestamp = unixTimestamp;
        PacketType = packetType;
        Payload = payload;
    }

    public int Sequence { get; }
    public long UnixTimestamp { get; }
    public int PacketType { get; }
    public string Payload { get; }
}

internal sealed class ReplayResult
{
    public ReplayResult(int replayedCount, bool checksumValid, bool orderingValid, bool success)
    {
        ReplayedCount = replayedCount;
        ChecksumValid = checksumValid;
        OrderingValid = orderingValid;
        Success = success;
    }

    public int ReplayedCount { get; }
    public bool ChecksumValid { get; }
    public bool OrderingValid { get; }
    public bool Success { get; }
}

internal static class PacketChecksum
{
    // FNV-1a 32-bit checksum over packet contract fields.
    // It is the FNV offset basis used by the FNV-1a (Fowler–Noll–Vo) hash algorithm
    public static uint Compute(int version, int sequence, long unixTimestamp, int packetType, byte[] payload)
    {
        const uint offset = 2166136261;

        uint hash = offset;
        Update(ref hash, BitConverter.GetBytes(version));
        Update(ref hash, BitConverter.GetBytes(sequence));
        Update(ref hash, BitConverter.GetBytes(unixTimestamp));
        Update(ref hash, BitConverter.GetBytes(packetType));
        Update(ref hash, BitConverter.GetBytes(payload.Length));
        Update(ref hash, payload);
        return hash;
    }

    private static void Update(ref uint hash, byte[] bytes)
    {
        const uint prime = 16777619;
        for (int i = 0; i < bytes.Length; i++)
        {
            hash ^= bytes[i];
            hash *= prime;
        }
    }
}