using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Displays;

namespace Sabk.Css.Declarations.Definitions.Display;

public abstract class OverflowDeclaration : Declaration, Accept<OverflowValues>
{
    protected OverflowDeclaration(CssProperties property) : base(property) { }

    public Declaration SetValue(OverflowValues value)
    {
        return SetValueBase(value.ToString());
    }
}
