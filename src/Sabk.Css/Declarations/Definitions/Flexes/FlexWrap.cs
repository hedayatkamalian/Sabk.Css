using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class FlexWrap : Declaration, Accept<FlexWrapValues>
{
    public FlexWrap() : base(Base.Enums.CssProperties.flex_wrap) { }
    public Declaration SetValue(FlexWrapValues value)
    {
        return SetValueBase(value.ToString());
    }
}
