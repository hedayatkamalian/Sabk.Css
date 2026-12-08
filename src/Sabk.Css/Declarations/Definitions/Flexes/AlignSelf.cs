using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class AlignSelf : Declaration, Accept<AlignSelfValues>, AcceptNormal
{
    public AlignSelf() : base(CssProperties.align_self) { }

    public Declaration SetValue(AlignSelfValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
