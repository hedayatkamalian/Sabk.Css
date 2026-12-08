using Sabk.Css.Base.Enums;
using Sabk.Css.Declarations.Definitions.General;

namespace Sabk.Css.Declarations.Definitions.Animations;

public class AnimationDuration : TimeListDeclaration
{
    public AnimationDuration() : base(CssProperties.animation_duration, allowNegative: false) { }
}
