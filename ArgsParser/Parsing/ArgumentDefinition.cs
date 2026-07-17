using ArgsParser.Converters;

namespace ArgsParser.Parsing;

internal sealed class ArgumentDefinition<T, TValue>
    : IArgumentDefinition<T>
{
    public string Name { get; }

    public bool IsFlag { get; }

    public bool Required { get; set; }

    public TValue? DefaultValue { get; set; }

    public Action<T, TValue> Setter { get; }

    public Func<TValue, bool>? Validator { get; set; }

    public string ValidationError { get; set; } = "";

    public ArgumentDefinition(
        string name,
        bool isFlag,
        Action<T, TValue> setter)
    {
        Name = name;
        IsFlag = isFlag;
        Setter = setter;
    }


    public void ApplyDefault(T target)
    {
        if (DefaultValue != null)
        {
            Setter(
                target,
                DefaultValue);
        }
    }


    public bool TrySet(
        string? value,
        T target,
        ConverterRegistry converters,
        out string? error)
    {
        TValue converted;


        if (IsFlag)
        {
            converted =
                (TValue)(object)true;
        }
        else
        {
            if (value == null)
            {
                error =
                    $"Argument '{Name}' requires value.";

                return false;
            }


            if (!converters.TryConvert(value, out converted))
            {
                error =
                    $"Invalid value '{value}' for '{Name}'.";

                return false;
            }
        }


        if (Validator != null &&
            !Validator(converted))
        {
            error =
                ValidationError;

            return false;
        }


        Setter(
            target,
            converted);


        error = null;

        return true;
    }
}