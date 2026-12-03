using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Sizes;

namespace Sabk.Css.Declarations.Definitions.Sizes;

public class Width : NumeralDeclaration, Accept<WidthValues>
{
    public Width() : base(CssProperties.width) { }

    public Declaration SetValue(WidthValues value)
    {
        return SetValueBase(value.ToString());
    }
}
