using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Fonts;

public class FontFamily : Declaration, Accept<FontFamilyValue>
{
    public FontFamily() : base(CssProperties.font_family)
    {

    }

    public Declaration SetValue(FontFamilyValue value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(string value)
    {
        return SetValueBase(new FontFamilyValue(value));
    }
}
