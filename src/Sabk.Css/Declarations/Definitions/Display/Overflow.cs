using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Displays;

namespace Sabk.Css.Declarations.Definitions.Display;

public class Overflow : Declaration, Accept<OverflowValues>
{
    public Overflow() : base(Base.Enums.CssProperties.overflow) { }

    protected Overflow(CssProperties property) : base(property) { }

    public Declaration SetValue(OverflowValues value)
    {
        return SetValueBase(value.ToString());
    }
}
