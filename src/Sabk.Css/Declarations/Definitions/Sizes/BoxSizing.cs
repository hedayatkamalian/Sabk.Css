using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Sizes;

namespace Sabk.Css.Declarations.Definitions.Sizes;

public class BoxSizing : Declaration, Accept<BoxSizingValues>
{
    public BoxSizing() : base(Base.Enums.CssProperties.box_sizing) { }

    public Declaration SetValue(BoxSizingValues value)
    {
        return SetValueBase(value.ToString());
    }
}
