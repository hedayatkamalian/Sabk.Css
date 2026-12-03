using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Values.Mixed;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Shorthands.Borders;

public class BorderWidth : ShortHandBase
{
    public BorderWidth() : base(CssProperties.border_width)
    {
    }

    public BorderWidth SetValue(WidthMixedValue value)
    {
        Value = value;
        return this;
    }

    public BorderWidth SetValue(NumeralLengthValue value)
    {
        Value = value;
        return this;
    }

    public BorderWidth SetValue(IEnumerable<NumeralLengthValue> values)
    {
        Value = new SimpleValue(JoinValues(values));
        return this;
    }

    public BorderWidth SetValue(IEnumerable<WidthMixedValue> values)
    {
        Value = new SimpleValue(JoinValues(values));
        return this;
    }
}
