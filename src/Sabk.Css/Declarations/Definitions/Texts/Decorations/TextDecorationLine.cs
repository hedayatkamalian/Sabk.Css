using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Texts.Decorations;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Texts.Decorations;

public class TextDecorationLine : Declaration, Accept<TextDecorationLineValues>
{
    public TextDecorationLine() : base(CssProperties.text_decoration_line)
    {
    }

    public Declaration SetValue(TextDecorationLineValues value)
    {
        Value = new SimpleValue(value.ToString().SpaceReplace(), true);
        return this;
    }
}
