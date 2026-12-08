using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Animations;

public class AnimationName : Declaration, Accept<string>
{
    public AnimationName() : base(CssProperties.animation_name) { }

    public Declaration SetValue(string value)
    {
        return SetValueBase(new SimpleValue(DeclarationValues.Name(value, nameof(value))));
    }

    public Declaration SetValue(params string[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => new SimpleValue(DeclarationValues.Name(v, nameof(values))), nameof(values)));
    }

    public Declaration SetNone()
    {
        return SetValueBase(new SimpleValue("none"));
    }
}
