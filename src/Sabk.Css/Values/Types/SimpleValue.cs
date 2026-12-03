using Sabk.Css.Base;

namespace Sabk.Css.Values.Types;

public class SimpleValue : ValueBase
{
    protected string _value { get; set; }

    public SimpleValue(string value, bool dashReplace = false)
    {
        _value = dashReplace ? value.DashReplace() : value;
    }

    public override string Value()
    {
        return _value;
    }
}
