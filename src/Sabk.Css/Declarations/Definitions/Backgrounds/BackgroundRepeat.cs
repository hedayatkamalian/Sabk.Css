using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Backgrounds;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundRepeat : Declaration, Accept<BackgroundRepeatValues>
{
    public BackgroundRepeat() : base(CssProperties.background_repeat)
    {
    }

    public Declaration SetValue(BackgroundRepeatValues value)
    {
        return SetValueBase(value.ToString());
    }
}
