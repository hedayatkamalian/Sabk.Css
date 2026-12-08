using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Displays;

namespace Sabk.Css.Declarations.Definitions.Display;

public class Visibility : Declaration, Accept<VisibilityValues>
{
    public Visibility() : base(CssProperties.visibility) { }

    public Declaration SetValue(VisibilityValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }
}
