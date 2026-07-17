namespace ArgsParser.Parsing;

public sealed class ArgumentBuilder<T, TValue>
{
    private readonly ArgumentDefinition<T, TValue>
        _definition;

    internal ArgumentBuilder(
        ArgumentDefinition<T, TValue> definition)
    {
        _definition = definition;
    }


    public void Required()
    {
        _definition.Required = true;
    }


    public ArgumentBuilder<T, TValue> Default(
        TValue value)
    {
        _definition.DefaultValue = value;

        return this;
    }


    public ArgumentBuilder<T, TValue> Validate(
        Func<TValue, bool> validator,
        string message)
    {
        _definition.Validator = validator;

        _definition.ValidationError = message;

        return this;
    }
}