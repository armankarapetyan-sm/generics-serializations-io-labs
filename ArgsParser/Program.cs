using ArgsParser.Converters;
using ArgsParser.Options;
using ArgsParser.Parsing;

namespace ArgsParser;

internal static class Program
{
    static void Main(string[] args)
    {
        var parser =
            new ArgumentParser<CopyOptions>();
        parser.Converters.Register(new TimeSpanConverter());
        parser.Converters.Register(new GuidConverter());


        parser
            .Register<string>(
                "source",
                (o, v) => o.Source = v)
            .Required();


        parser
            .Register<string>(
                "destination",
                (o, v) => o.Destination = v)
            .Required();


        parser
            .Register<int>(
                "bufferSize",
                (o, v) => o.BufferSize = v)
            .Default(4096)
            .Validate(
                x => x > 0,
                "Buffer size must be positive.");
        parser
            .Register<TimeSpan>(
                "timeout",
                (o, v) => o.Timeout = v
            )
            .Default(TimeSpan.FromSeconds(15));


        parser
            .RegisterFlag(
                "overwrite",
                (o, v) => o.Overwrite = v);


        parser
            .RegisterFlag(
                "verify",
                (o, v) => o.Verify = v);


        if (!parser.TryParse(
                args,
                out var options,
                out var error))
        {
            Console.WriteLine(error);
            return;
        }


        Console.WriteLine(
            $"Source      : {options.Source}");

        Console.WriteLine(
            $"Destination : {options.Destination}");

        Console.WriteLine(
            $"Buffer      : {options.BufferSize}");

        Console.WriteLine(
            $"Overwrite   : {options.Overwrite}");

        Console.WriteLine(
            $"Verify      : {options.Verify}");

        Console.WriteLine(
            $"Timeout      : {options.Timeout}");
    }
}