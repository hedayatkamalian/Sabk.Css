using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.General;
using Sabk.Css.Values.Functions;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.General;

public class ColorDeclaration : Declaration
      , Accept<CssColorValues>, Accept<FunctionValue<ColorFunctions>>, Accept<RgbColorValue>
{
    public ColorDeclaration(CssProperties property) : base(property)
    {
    }

    public Declaration SetValue(CssColorValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetValue(FunctionValue<ColorFunctions> value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(RgbColorValue value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(string value)
    {
        return SetValueBase(new RgbColorValue(value));
    }

    public Declaration SetTransparent()
    {
        return SetValueBase(new SimpleValue("transparent"));
    }

}
