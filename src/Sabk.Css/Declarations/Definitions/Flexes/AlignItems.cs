using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class AlignItems : Declaration, Accept<AlignItemsValues>, AcceptNormal
{
    public AlignItems() : base(Base.Enums.CssProperties.align_items) { }
    public Declaration SetValue(AlignItemsValues value)
    {
        return SetValueBase(value.ToString().SpaceReplace());
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
