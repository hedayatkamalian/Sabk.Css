using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Outlines;

public class OutlineOffset : Declaration, Accept<NumeralLengthValue>, Accept<MathValue>
{
    public OutlineOffset() : base(CssProperties.outline_offset) { }

    public Declaration SetValue(NumeralLengthValue value)
    {
        return SetValueBase(value ?? throw new ArgumentNullException(nameof(value)));
    }

    public Declaration SetValue(MathValue value)
    {
        return SetValueBase(value ?? throw new ArgumentNullException(nameof(value)));
    }
}
