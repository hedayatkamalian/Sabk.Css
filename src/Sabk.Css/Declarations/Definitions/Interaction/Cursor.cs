using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Interaction;

namespace Sabk.Css.Declarations.Definitions.Interaction;

public class Cursor : Declaration, Accept<CursorValues>
{
    public Cursor() : base(CssProperties.cursor) { }

    public Declaration SetValue(CursorValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }
}
