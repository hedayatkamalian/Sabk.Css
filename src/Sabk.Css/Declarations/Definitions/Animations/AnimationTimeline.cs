using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Animations;

public class AnimationTimeline : Declaration, Accept<string>
{
    public AnimationTimeline() : base(CssProperties.animation_timeline) { }

    public Declaration SetValue(string value)
    {
        return SetValueBase(new SimpleValue(DeclarationValues.DashedName(value, nameof(value))));
    }

    public Declaration SetValue(params string[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => new SimpleValue(DeclarationValues.DashedName(v, nameof(values))), nameof(values)));
    }

    public Declaration SetAuto()
    {
        return SetValueBase(new SimpleValue("auto"));
    }

    public Declaration SetNone()
    {
        return SetValueBase(new SimpleValue("none"));
    }
}
