using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Texts.Aligns;

namespace Sabk.Css.Declarations.Definitions.Texts.TextAligns;

public class TextAlign : Declaration, Accept<TextAlignValues>
{
    public TextAlign() : base(CssProperties.text_align) { }

    public Declaration SetValue(TextAlignValues value)
    {
        return SetValueBase(value.ToString());
    }
}
