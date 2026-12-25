using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Fonts;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Fonts;

public class FontWeight : Declaration, Accept<FontWeightValues>, Accept<NumeralValue>, AcceptNormal
{
    public FontWeight() : base(CssProperties.font_weight)
    {
    }

    public Declaration SetValue(FontWeightValues value)
    {
        Value = new SimpleValue(value.ToString().Replace("_", ""));
        return this;
    }

    public Declaration SetValue(NumeralValue value)
    {
        return SetValueBase(DeclarationValues.InRange(value, 1, 1000, nameof(value)));
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
