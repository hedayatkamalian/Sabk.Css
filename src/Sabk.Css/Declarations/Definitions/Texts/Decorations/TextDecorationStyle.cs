using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Texts.Decorations;

namespace Sabk.Css.Declarations.Definitions.Texts.Decorations;

public class TextDecorationStyle : Declaration, Accept<TextDecorationStyleValues>
{
    public TextDecorationStyle() : base(CssProperties.text_decoration_style)
    {

    }

    public Declaration SetValue(TextDecorationStyleValues value)
    {
        return SetValueBase(value.ToString());
    }
}
