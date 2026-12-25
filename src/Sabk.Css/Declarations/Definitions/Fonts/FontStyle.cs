using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Fonts;
using Sabk.Css.Values.Types;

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

    public Declaration SetOblique(AngleValue angle)
    {
        return SetValueBase(ValueList.Space(new SimpleValue(FontStyleValues.oblique.ToString()), DeclarationValues.DegreesInRange(angle, -90, 90, nameof(angle))));
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
