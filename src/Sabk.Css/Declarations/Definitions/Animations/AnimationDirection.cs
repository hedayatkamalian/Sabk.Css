using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Animations;

namespace Sabk.Css.Declarations.Definitions.Animations;

public class AnimationDirection : Declaration, Accept<AnimationDirectionValues>, AcceptNormal
{
    public AnimationDirection() : base(CssProperties.animation_direction) { }

    public Declaration SetValue(AnimationDirectionValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }

    public Declaration SetValue(params AnimationDirectionValues[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => DeclarationValues.Keyword(v), nameof(values)));
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
