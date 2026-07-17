namespace ArgsParser.Converters;

public sealed class ConverterRegistry
{
    private readonly Dictionary<Type, object> _converters = new();


    public void Register<T>(
        IValueConverter<T> converter)
    {
        _converters[typeof(T)] = converter;
    }


    public bool TryConvert<T>(
        string value,
        out T result)
    {
        if (_converters.TryGetValue(
                typeof(T),
                out var converter))
        {
            return ((IValueConverter<T>)converter)
                .TryConvert(
                    value,
                    out result);
        }


        if (typeof(T).IsEnum)
        {
            return new EnumConverter<T>()
                .TryConvert(
                    value,
                    out result);
        }


        return new DefaultValueConverter<T>()
            .TryConvert(
                value,
                out result);
    }
}