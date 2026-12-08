using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class FlexGrow : Declaration, Accept<NumeralValue>, Accept<MathValue>
{
    public FlexGrow() : base(CssProperties.flex_grow) { }

    public Declaration SetValue(NumeralValue value)
    {
        return SetValueBase(DeclarationValues.NonNegative(value, nameof(value)));
    }

    public Declaration SetValue(MathValue value)
    {
        return SetValueBase(value ?? throw new ArgumentNullException(nameof(value)));
    }
}
