using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Flexes;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class AlignContent : Declaration, Accept<AlignContentValues>, AcceptNormal
{
    public AlignContent() : base(CssProperties.align_content) { }

    public Declaration SetValue(AlignContentValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
