using System.Globalization;
using Sabk.Css.Base;

namespace Sabk.Css.Values.Types;

public class PercentValue : ValueBase
{
    protected float _value { get; set; }

    public PercentValue(float value)
    {
        _value = value;
    }

    public override string Value()
    {
        return $"{_value.ToString(CultureInfo.InvariantCulture)}%";
    }

    public static PercentValue Make(float value)
    {
        return new PercentValue(value);
    }

    public static PercentValue Make(int value)
    {
        return new PercentValue(value);
    }
}
