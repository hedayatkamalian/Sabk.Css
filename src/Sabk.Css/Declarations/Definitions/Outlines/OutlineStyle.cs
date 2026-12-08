using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Outlines;

namespace Sabk.Css.Declarations.Definitions.Outlines;

public class OutlineStyle : Declaration, Accept<OutlineStyleValues>
{
    public OutlineStyle() : base(CssProperties.outline_style) { }

    public Declaration SetValue(OutlineStyleValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }
}
