using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Texts.WhiteSpaces;

namespace Sabk.Css.Declarations.Definitions.Texts.WhiteSpaces;

public class WhiteSpace : Declaration, Accept<WhiteSpaceValues>, AcceptNormal
{
    public WhiteSpace() : base(CssProperties.white_space)
    {
    }

    public Declaration SetValue(WhiteSpaceValues value)
    {
        return SetValueBase(value.ToString().SpaceReplace());
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
