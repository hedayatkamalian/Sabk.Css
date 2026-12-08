using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Transitions;

public class TransitionProperty : Declaration, Accept<CssProperties>
{
    public TransitionProperty() : base(CssProperties.transition_property) { }

    public Declaration SetValue(CssProperties value)
    {
        return SetValueBase(new SimpleValue(value.ToString(), true));
    }

    public Declaration SetValue(params CssProperties[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => new SimpleValue(v.ToString(), true), nameof(values)));
    }

    public Declaration SetAll()
    {
        return SetValueBase(new SimpleValue("all"));
    }

    public Declaration SetNone()
    {
        return SetValueBase(new SimpleValue("none"));
    }
}
