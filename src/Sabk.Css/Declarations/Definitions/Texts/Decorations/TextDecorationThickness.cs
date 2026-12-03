using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Texts.Decorations;

namespace Sabk.Css.Declarations.Definitions.Texts.Decorations;

public class TextDecorationThickness : NumeralDeclaration
    , Accept<TextDecorationThicknessValues>
{
    public TextDecorationThickness() : base(CssProperties.text_decoration_thickness)
    {
    }

    public Declaration SetValue(TextDecorationThicknessValues value)
    {
        return SetValueBase(value.ToString());
    }

}
