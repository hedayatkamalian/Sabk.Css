using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Borders;

namespace Sabk.Css.Declarations.Definitions.Borders.All;

public class BorderXWidth : NumeralDeclaration, Accept<BorderWidthValues>
{
    public BorderXWidth(CssProperties propertyName) : base(propertyName)
    {
    }

    public Declaration SetValue(BorderWidthValues value)
    {
        return SetValueBase(value.ToString());
    }
}
