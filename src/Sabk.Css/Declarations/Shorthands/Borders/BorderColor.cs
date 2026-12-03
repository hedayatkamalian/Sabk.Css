using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Values.Mixed;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Shorthands.Borders;

public class BorderColor : ShortHandBase
{
    public BorderColor() : base(CssProperties.border_color)
    {
    }

    public ShortHandBase SetValue(IEnumerable<ColorMixedValue> values)
    {
        Value = new SimpleValue(JoinValues(values));
        return this;
    }

    public ShortHandBase SetValue(ColorMixedValue value)
    {
        return SetValue(new ColorMixedValue[] { value });
    }

    public ShortHandBase SetValue(RgbColorValue value)
    {
        Value = value;
        return this;
    }

    public ShortHandBase SetValue(string value)
    {
        Value = new RgbColorValue(value);
        return this;
    }
}
