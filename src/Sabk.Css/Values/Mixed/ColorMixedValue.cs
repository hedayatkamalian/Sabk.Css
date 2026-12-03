using Sabk.Css.Base;
using Sabk.Css.Values.Constants.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Values.Mixed;

public class ColorMixedValue : MixedValue
{

    public ColorMixedValue(CssColorValues value)
    {
        _mixedValue = new SimpleValue(value.ToString().DashReplace());
    }

    public ColorMixedValue(RgbColorValue value)
    {
        _mixedValue = value;
    }

    public ColorMixedValue(string value)
    {
        _mixedValue = new RgbColorValue(value);
    }

}
