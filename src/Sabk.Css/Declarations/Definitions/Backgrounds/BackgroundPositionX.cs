using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Backgrounds;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundPositionX : Declaration,
    Accept<BackgroundPositionXValues>, Accept<NumeralLengthValue>, Accept<PercentValue>
{
    public BackgroundPositionX() : base(CssProperties.background_position_x)
    {
    }

    public Declaration SetValue(BackgroundPositionXValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetValue(NumeralLengthValue value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(PercentValue value)
    {
        return SetValueBase(value);
    }
}
