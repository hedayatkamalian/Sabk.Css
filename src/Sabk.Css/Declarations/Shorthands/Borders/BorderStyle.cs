using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Values.Constants.Borders;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Shorthands.Borders;

public class BorderStyle : ShortHandBase
{
    public BorderStyle() : base(CssProperties.border_style)
    {
    }

    public BorderStyle SetValue(IEnumerable<BorderStyleValues> values)
    {
        Value = new SimpleValue(string.Join(" ", values.Select(p => p.ToString().DashReplace())));
        return this;
    }

    public BorderStyle SetValue(BorderStyleValues value)
    {
        Value = new SimpleValue(value.ToString().DashReplace());
        return this;
    }
}
