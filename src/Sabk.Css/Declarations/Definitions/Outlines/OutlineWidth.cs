using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;
using Sabk.Css.Values.Constants.Borders;

namespace Sabk.Css.Declarations.Definitions.Outlines;

public class OutlineWidth : Declaration, Accept<NumeralLengthValue>, Accept<BorderWidthValues>, Accept<MathValue>
{
    public OutlineWidth() : base(CssProperties.outline_width) { }

    public Declaration SetValue(NumeralLengthValue value)
    {
        return SetValueBase(DeclarationValues.NonNegative(value, nameof(value)));
    }

    public Declaration SetValue(BorderWidthValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetValue(MathValue value)
    {
        return SetValueBase(value ?? throw new ArgumentNullException(nameof(value)));
    }
}
