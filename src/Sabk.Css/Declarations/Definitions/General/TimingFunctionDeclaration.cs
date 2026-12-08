using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Animations;

namespace Sabk.Css.Declarations.Definitions.General;

public class TimingFunctionDeclaration : Declaration, Accept<TimingFunctionValues>
{
    public TimingFunctionDeclaration(CssProperties property) : base(property) { }

    public Declaration SetValue(TimingFunctionValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }

    public Declaration SetValue(params TimingFunctionValues[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => DeclarationValues.Keyword(v), nameof(values)));
    }
}
