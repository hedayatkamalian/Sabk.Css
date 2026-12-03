using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class FlexDirection : Declaration, Accept<FlexDirectionValues>
{
    public FlexDirection() : base(Base.Enums.CssProperties.flex_direction) { }
    public Declaration SetValue(FlexDirectionValues value)
    {
        return SetValueBase(value.ToString());
    }
}
