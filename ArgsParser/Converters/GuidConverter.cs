namespace ArgsParser.Converters;

public sealed class GuidConverter
    : IValueConverter<Guid>
{
    public bool TryConvert(
        string value,
        out Guid result)
    {
        return Guid.TryParse(
            value,
            out result);
    }
}