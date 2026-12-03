using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Borders;

namespace Sabk.Css.Declarations.Definitions.Borders.All;

public abstract class BorderXStyle : Declaration, Accept<BorderStyleValues>
{
    protected BorderXStyle(CssProperties propertyName) : base(propertyName)
    {
    }

    public Declaration SetValue(BorderStyleValues value)
    {
        return SetValueBase(value.ToString());
    }
}
