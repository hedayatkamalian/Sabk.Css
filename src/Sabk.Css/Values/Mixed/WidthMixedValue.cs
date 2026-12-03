using Sabk.Css.Base;
using Sabk.Css.Values.Constants.Borders;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Values.Mixed;

public class WidthMixedValue : MixedValue
{
    public WidthMixedValue(BorderWidthValues value)
    {
        _mixedValue = new SimpleValue(value.ToString().DashReplace());
    }

    public WidthMixedValue(NumeralLengthValue value)
    {
        _mixedValue = value;
    }
}
