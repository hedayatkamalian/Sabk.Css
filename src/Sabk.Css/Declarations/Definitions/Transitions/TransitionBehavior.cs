using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Transitions;

namespace Sabk.Css.Declarations.Definitions.Transitions;

public class TransitionBehavior : Declaration, Accept<TransitionBehaviorValues>, AcceptNormal
{
    public TransitionBehavior() : base(CssProperties.transition_behavior) { }

    public Declaration SetValue(TransitionBehaviorValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }

    public Declaration SetValue(params TransitionBehaviorValues[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => DeclarationValues.Keyword(v), nameof(values)));
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
