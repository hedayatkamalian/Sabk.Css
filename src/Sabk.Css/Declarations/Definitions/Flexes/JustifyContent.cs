using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class JustifyContent : Declaration, Accept<JustifyContentValues>, AcceptNormal
{
    public JustifyContent() : base(CssProperties.justify_content) { }

    public Declaration SetValue(JustifyContentValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
