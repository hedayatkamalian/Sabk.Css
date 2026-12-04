using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class JustifyItems : Declaration, Accept<JustifyItemsValues>, AcceptNormal
{
    public JustifyItems() : base(CssProperties.justify_items) { }
    public Declaration SetValue(JustifyItemsValues value)
    {
        return SetValueBase(value.ToString().SpaceReplace());
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
