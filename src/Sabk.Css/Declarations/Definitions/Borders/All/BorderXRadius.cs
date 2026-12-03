using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Borders.All;

public abstract class BorderXRadius : Declaration,
    AcceptFirstOrBoth<NumeralLengthValue, NumeralLengthValue>,
    AcceptFirstOrBoth<PercentValue, PercentValue>
{
    protected BorderXRadius(CssProperties propertyName) : base(propertyName)
    {
    }

    public Declaration SetValue(NumeralLengthValue firstValue)
    {
        return SetValueBase(firstValue);
    }

    public Declaration SetValue(NumeralLengthValue firstValue, NumeralLengthValue secondValue)
    {
        return SetValueBase(new ValueBase[] { firstValue, secondValue });
    }

    public Declaration SetValue(PercentValue firstValue)
    {
        return SetValueBase(firstValue);
    }

    public Declaration SetValue(PercentValue firstValue, PercentValue secondValue)
    {
        return SetValueBase(new ValueBase[] { firstValue, secondValue });
    }
}
