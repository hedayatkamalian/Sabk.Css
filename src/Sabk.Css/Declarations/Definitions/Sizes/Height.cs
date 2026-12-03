using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Sizes;

namespace Sabk.Css.Declarations.Definitions.Sizes;

public class Height : NumeralDeclaration , Accept<HeightValues>
{
    public Height() : base(CssProperties.height) { }

    public Declaration SetValue(HeightValues value)
    {
        return SetValueBase(value.ToString());
    }
}
