using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Animations;

namespace Sabk.Css.Declarations.Definitions.Animations;

public class AnimationComposition : Declaration, Accept<AnimationCompositionValues>
{
    public AnimationComposition() : base(CssProperties.animation_composition) { }

    public Declaration SetValue(AnimationCompositionValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }

    public Declaration SetValue(params AnimationCompositionValues[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => DeclarationValues.Keyword(v), nameof(values)));
    }
}
