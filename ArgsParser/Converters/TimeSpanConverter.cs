using System.Globalization;

namespace ArgsParser.Converters;

public sealed class TimeSpanConverter
    : IValueConverter<TimeSpan>
{
    public bool TryConvert(
        string value,
        out TimeSpan result)
    {
        return TimeSpan.TryParse(
            value,
            CultureInfo.InvariantCulture,
            out result);
    }
}