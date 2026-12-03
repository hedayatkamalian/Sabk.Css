using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Backgrounds;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundClip : Declaration, Accept<BackgroundClipValues>
{
    public BackgroundClip() : base(CssProperties.background_clip)
    {
    }

    public Declaration SetValue(BackgroundClipValues value)
    {
        return SetValueBase(value.ToString());
    }
}
