using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Fonts;

namespace Sabk.Css.Declarations.Definitions.Fonts;

public class FontStyle : Declaration, Accept<FontStyleValues>, AcceptNormal
{
    public FontStyle() : base(CssProperties.font_style)
    {
    }

    public Declaration SetValue(FontStyleValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
