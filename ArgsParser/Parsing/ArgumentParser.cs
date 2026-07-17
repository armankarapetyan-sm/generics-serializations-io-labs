using ArgsParser.Converters;

namespace ArgsParser.Parsing;

public sealed class ArgumentParser<T>
    where T : new()
{
    private readonly Dictionary<string, IArgumentDefinition<T>>
        _arguments =
            new(StringComparer.OrdinalIgnoreCase);

    public ConverterRegistry Converters { get; }

    public ArgumentParser()
    {
        Converters = new ConverterRegistry();
    }


    public ArgumentBuilder<T, TValue> Register<TValue>(
        string name,
        Action<T, TValue> setter)
    {
        var definition =
            new ArgumentDefinition<T, TValue>(
                name,
                false,
                setter);

        _arguments.Add(
            name,
            definition);


        return new ArgumentBuilder<T, TValue>(
            definition);
    }


    public ArgumentBuilder<T, bool> RegisterFlag(
        string name,
        Action<T, bool> setter)
    {
        var definition =
            new ArgumentDefinition<T, bool>(
                name,
                true,
                setter);


        _arguments.Add(
            name,
            definition);


        return new ArgumentBuilder<T, bool>(
            definition);
    }


    public bool TryParse(
        string[] args,
        out T result,
        out string? error)
    {
        result = new T();

        error = null;


        var used =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);


        // defaults
        foreach (var argument in _arguments.Values)
        {
            argument.ApplyDefault(result);
        }


        for (int i = 0; i < args.Length; i++)
        {
            var name = args[i];


            if (name.StartsWith("--"))
            {
                name = name[2..];
            }


            if (!_arguments.TryGetValue(
                    name,
                    out var definition))
            {
                error =
                    $"Unknown argument '{name}'";

                return false;
            }


            string? value = null;


            if (!definition.IsFlag)
            {
                if (i + 1 >= args.Length)
                {
                    error =
                        $"Argument '{name}' requires value";

                    return false;
                }


                value = args[++i];
            }


            if (!definition.TrySet(
                    value,
                    result,
                    Converters,
                    out error))
            {
                return false;
            }


            used.Add(name);
        }


        foreach (var argument in _arguments.Values)
        {
            if (argument.Required &&
                !used.Contains(argument.Name))
            {
                error =
                    $"Missing required argument '{argument.Name}'.";

                return false;
            }
        }


        return true;
    }
}