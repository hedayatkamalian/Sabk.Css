using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Animations;

public class AnimationIterationCount : Declaration, Accept<NumeralValue>
{
    public AnimationIterationCount() : base(CssProperties.animation_iteration_count) { }

    public Declaration SetValue(NumeralValue value)
    {
        return SetValueBase(DeclarationValues.NonNegative(value, nameof(value)));
    }

    public Declaration SetValue(params NumeralValue[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => DeclarationValues.NonNegative(v, nameof(values)), nameof(values)));
    }

    public Declaration SetInfinite()
    {
        return SetValueBase(new SimpleValue("infinite"));
    }
}
