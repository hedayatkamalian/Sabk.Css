using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Backgrounds;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundSize : Declaration
    , Accept<BackgroundSizeValues>, AcceptFirstOrBoth<NumeralLengthValue, NumeralLengthValue>, AcceptFirstOrBoth<PercentValue, PercentValue>
{
    public BackgroundSize() : base(CssProperties.background_size)
    {
    }

    public Declaration SetValue(BackgroundSizeValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetValue(NumeralLengthValue firstValue)
    {
        return SetValueBase(firstValue);
    }

    public Declaration SetValue(NumeralLengthValue firstValue, NumeralLengthValue secondValue)
    {
        Value = new SimpleValue($"{firstValue.Value()} {secondValue.Value()}");
        return this;
    }

    public Declaration SetValue(PercentValue firstValue)
    {
        return SetValueBase(firstValue);
    }

    public Declaration SetValue(PercentValue firstValue, PercentValue secondValue)
    {
        Value = new SimpleValue($"{firstValue.Value()} {secondValue.Value()}");
        return this;
    }
}
