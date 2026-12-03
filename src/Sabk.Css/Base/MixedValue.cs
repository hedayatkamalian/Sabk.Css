namespace Sabk.Css.Base;

public class MixedValue : ValueBase
{
    protected ValueBase? _mixedValue { get; set; }

    public override string Value()
    {
        return _mixedValue?.Value() ?? string.Empty;
    }
}
