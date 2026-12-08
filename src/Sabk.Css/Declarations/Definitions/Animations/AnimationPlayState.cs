using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Animations;

namespace Sabk.Css.Declarations.Definitions.Animations;

public class AnimationPlayState : Declaration, Accept<AnimationPlayStateValues>
{
    public AnimationPlayState() : base(CssProperties.animation_play_state) { }

    public Declaration SetValue(AnimationPlayStateValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }

    public Declaration SetValue(params AnimationPlayStateValues[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => DeclarationValues.Keyword(v), nameof(values)));
    }
}
