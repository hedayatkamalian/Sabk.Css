using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Animations;

namespace Sabk.Css.Declarations.Definitions.Animations;

public class AnimationFillMode : Declaration, Accept<AnimationFillModeValues>
{
    public AnimationFillMode() : base(CssProperties.animation_fill_mode) { }

    public Declaration SetValue(AnimationFillModeValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }

    public Declaration SetValue(params AnimationFillModeValues[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => DeclarationValues.Keyword(v), nameof(values)));
    }
}
