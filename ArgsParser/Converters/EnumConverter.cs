namespace ArgsParser.Converters;

public sealed class EnumConverter<T>
    : IValueConverter<T>
{
    public bool TryConvert(
        string value,
        out T result)
    {
        try
        {
            result =
                (T)Enum.Parse(
                    typeof(T),
                    value,
                    true);

            return true;
        }
        catch
        {
            result = default!;
            return false;
        }
    }
}