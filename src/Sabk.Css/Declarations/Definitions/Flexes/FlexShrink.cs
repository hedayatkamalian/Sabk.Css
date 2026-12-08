using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class FlexShrink : Declaration, Accept<NumeralValue>, Accept<MathValue>
{
    public FlexShrink() : base(CssProperties.flex_shrink) { }

    public Declaration SetValue(NumeralValue value)
    {
        return SetValueBase(DeclarationValues.NonNegative(value, nameof(value)));
    }

    public Declaration SetValue(MathValue value)
    {
        return SetValueBase(value ?? throw new ArgumentNullException(nameof(value)));
    }
}
