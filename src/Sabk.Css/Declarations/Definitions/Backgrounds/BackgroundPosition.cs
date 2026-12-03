using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Backgrounds;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundPosition : Declaration,
    AcceptFirstOrBoth<BackgroundPositionXValues, BackgroundPositionYValues>,
    AcceptFirstOrBoth<NumeralLengthValue, NumeralLengthValue>,
    AcceptFirstOrBoth<PercentValue, PercentValue>

{
    public BackgroundPosition() : base(CssProperties.background_position)
    {
    }

    public Declaration SetValue(BackgroundPositionXValues firstValue)
    {
        return SetValueBase(firstValue.ToString());
    }

    public Declaration SetValue(BackgroundPositionXValues firstValue, BackgroundPositionYValues secondValue)
    {
        return SetValueBase(firstValue.ToString(), secondValue.ToString());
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
