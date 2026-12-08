using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class JustifySelf : Declaration, Accept<JustifySelfValues>, AcceptNormal
{
    public JustifySelf() : base(CssProperties.justify_self) { }

    public Declaration SetValue(JustifySelfValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
