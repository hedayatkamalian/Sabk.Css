using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Values.Constants.General;

namespace Sabk.Css.Values.Types;

public class AttrValue : ValueBase
{
    public string Name { get; private set; }
    private readonly string? _type;
    private readonly ValueBase? _fallback;

    public AttrValue(string name, ValueBase? fallback = null) : this(name, null, fallback)
    {
    }

    private AttrValue(string name, string? type, ValueBase? fallback)
    {
        Name = CssIdentifier.Validate(name, nameof(name));
        _type = type;
        _fallback = fallback;
    }

    public static AttrValue RawString(string name, ValueBase? fallback = null)
    {
        return new AttrValue(name, "raw-string", fallback);
    }

    public static AttrValue Type(string name, AttrSyntaxTypes syntax, ValueBase? fallback = null)
    {
        if (!Enum.IsDefined(typeof(AttrSyntaxTypes), syntax))
        {
            throw new ArgumentOutOfRangeException(nameof(syntax), syntax, null);
        }

        return new AttrValue(name, $"type(<{syntax.ToString().DashReplace()}>)", fallback);
    }

    public static AttrValue Unit(string name, LengthUnits unit, ValueBase? fallback = null)
    {
        if (!Enum.IsDefined(typeof(LengthUnits), unit))
        {
            throw new ArgumentOutOfRangeException(nameof(unit), unit, null);
        }

        return new AttrValue(name, unit.ToString(), fallback);
    }

    public override string Value()
    {
        var argument = _type == null ? Name : $"{Name} {_type}";
        return _fallback == null ? $"attr({argument})" : $"attr({argument}, {_fallback.Value()})";
    }
}
