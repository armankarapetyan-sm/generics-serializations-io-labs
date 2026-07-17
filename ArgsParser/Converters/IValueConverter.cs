namespace ArgsParser.Converters;

public interface IValueConverter<T>
{
    bool TryConvert(
        string value,
        out T result);
}