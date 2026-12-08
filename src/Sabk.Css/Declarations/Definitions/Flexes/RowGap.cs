using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class RowGap : NumeralDeclaration, AcceptNormal
{
    public RowGap() : base(CssProperties.row_gap) { }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
