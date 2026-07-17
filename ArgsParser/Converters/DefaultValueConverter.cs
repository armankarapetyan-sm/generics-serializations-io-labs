using System.Globalization;

namespace ArgsParser.Converters;

public sealed class DefaultValueConverter<T>
    : IValueConverter<T>
{
    public bool TryConvert(
        string value,
        out T result)
    {
        try
        {
            result =
                (T)Convert.ChangeType(
                    value,
                    typeof(T),
                    CultureInfo.InvariantCulture);

            return true;
        }
        catch
        {
            result = default!;
            return false;
        }
    }
}