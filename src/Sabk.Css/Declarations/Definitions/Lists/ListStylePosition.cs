using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Lists;

namespace Sabk.Css.Declarations.Definitions.Lists;

public class ListStylePosition : Declaration, Accept<ListStylePositionValues>
{
    public ListStylePosition() : base(Base.Enums.CssProperties.list_style_position) { }

    public Declaration SetValue(ListStylePositionValues value)
    {
        return SetValueBase(value.ToString());
    }
}
