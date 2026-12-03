using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Displays;

namespace Sabk.Css.Declarations.Definitions.Display;

public class Display : Declaration, Accept<DisplayValues>
{
    public Display() : base(CssProperties.display)
    {
    }

    public Declaration SetValue(DisplayValues value)
    {
        return SetValueBase(value.ToString());
    }
}
