using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.General;

public class NumeralDeclaration : Declaration
    , Accept<NumeralLengthValue>, Accept<PercentValue>, Accept<MathValue>, Accept<EnvValue>, Accept<AttrValue>
{
    public NumeralDeclaration(CssProperties propertyName) : base(propertyName) { }

    public Declaration SetValue(NumeralLengthValue value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(NumeralValue value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(PercentValue value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(MathValue value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(EnvValue value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(AttrValue value)
    {
        return SetValueBase(value);
    }
}
