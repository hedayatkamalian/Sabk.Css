using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Displays;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Display;

public class Overflow : OverflowDeclaration, AcceptFirstOrBoth<OverflowValues, OverflowValues>
{
    public Overflow() : base(CssProperties.overflow) { }

    public Declaration SetValue(OverflowValues x, OverflowValues y)
    {
        return SetValueBase(ValueList.Space(DeclarationValues.Keyword(x), DeclarationValues.Keyword(y)));
    }
}
