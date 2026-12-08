using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class FlexBasis : NumeralDeclaration, Accept<FlexBasisValues>
{
    public FlexBasis() : base(CssProperties.flex_basis) { }

    public Declaration SetValue(FlexBasisValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }
}
