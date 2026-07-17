using ArgsParser.Converters;

namespace ArgsParser.Parsing;

internal interface IArgumentDefinition<T>
{
    string Name { get; }

    bool IsFlag { get; }

    bool Required { get; }

    void ApplyDefault(T target);

    bool TrySet(
        string? value,
        T target,
        ConverterRegistry converters,
        out string? error);
}