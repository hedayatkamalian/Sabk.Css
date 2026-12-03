using Sabk.Css.Base;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Values.Mixed;

public class LengthPercentMixedValue : MixedValue
{
    public LengthPercentMixedValue(NumeralLengthValue value)
    {
        _mixedValue = value;
    }

    public LengthPercentMixedValue(PercentValue value)
    {
        _mixedValue = value;
    }
}
