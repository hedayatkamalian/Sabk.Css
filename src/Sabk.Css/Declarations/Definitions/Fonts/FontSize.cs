using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Fonts;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Fonts;

public class FontSize : Declaration,
    Accept<FontSizeValues>, Accept<NumeralLengthValue>, Accept<PercentValue>
{
    public FontSize() : base(CssProperties.font_size)
    {
    }

    public Declaration SetValue(FontSizeValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetValue(NumeralLengthValue value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(PercentValue value)
    {
        return SetValueBase(value);
    }
}
