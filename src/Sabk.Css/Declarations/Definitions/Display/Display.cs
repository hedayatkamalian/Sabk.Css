using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Displays;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Display;

public class Display : Declaration, Accept<DisplayValues>, AcceptFirstOrBoth<DisplayOutsideValues, DisplayInsideValues>
{
    public Display() : base(CssProperties.display)
    {
    }

    public Declaration SetValue(DisplayValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetValue(DisplayOutsideValues outside)
    {
        return SetValueBase(DeclarationValues.Keyword(outside));
    }

    public Declaration SetValue(DisplayOutsideValues outside, DisplayInsideValues inside)
    {
        return SetValueBase(ValueList.Space(DeclarationValues.Keyword(outside), DeclarationValues.Keyword(inside)));
    }

    public Declaration SetListItem(DisplayOutsideValues outside)
    {
        return SetValueBase(ValueList.Space(DeclarationValues.Keyword(outside), new SimpleValue("list-item")));
    }
}
