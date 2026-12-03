using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Positions;

namespace Sabk.Css.Declarations.Definitions.Positions;

public class VerticalAlign : NumeralDeclaration, Accept<VerticalAlignValues>
{
    public VerticalAlign() : base(Base.Enums.CssProperties.vertical_align) { }
    public Declaration SetValue(VerticalAlignValues value)
    {
        return SetValueBase(value.ToString());
    }
}
