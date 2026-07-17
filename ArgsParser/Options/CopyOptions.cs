namespace ArgsParser.Options;

public sealed class CopyOptions
{
    public string Source { get; set; } = "";

    public string Destination { get; set; } = "";

    public int BufferSize { get; set; }

    public bool Overwrite { get; set; }

    public bool Verify { get; set; }

    public TimeSpan Timeout { get; set; }
}