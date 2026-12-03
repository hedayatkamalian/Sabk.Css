using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Backgrounds;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundPositionY : Declaration
    , Accept<BackgroundPositionYValues>, Accept<NumeralLengthValue>, Accept<PercentValue>
{
    public BackgroundPositionY() : base(CssProperties.background_position_y)
    {
    }

    public Declaration SetValue(BackgroundPositionYValues value)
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
