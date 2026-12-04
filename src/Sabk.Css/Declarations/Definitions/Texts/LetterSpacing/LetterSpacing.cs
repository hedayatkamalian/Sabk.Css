using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;

namespace Sabk.Css.Declarations.Definitions.Texts.LetterSpacing;

public class LetterSpacing : NumeralDeclaration, AcceptNormal
{
    public LetterSpacing() : base(CssProperties.letter_spacing)
    {
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
