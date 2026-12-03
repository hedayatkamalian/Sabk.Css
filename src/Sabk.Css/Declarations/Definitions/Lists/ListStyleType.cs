using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Lists;

namespace Sabk.Css.Declarations.Definitions.Lists;

public class ListStyleType : Declaration, Accept<ListStyleTypeValues>
{
    public ListStyleType() : base(Base.Enums.CssProperties.list_style_type) { }
    public Declaration SetValue(ListStyleTypeValues value)
    {
        return SetValueBase(value.ToString());
    }
}
