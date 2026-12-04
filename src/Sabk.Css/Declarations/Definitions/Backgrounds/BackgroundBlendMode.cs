using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Backgrounds;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundBlendMode : Declaration, Accept<BackgroundBlendModeValues>, AcceptNormal
{
    public BackgroundBlendMode() : base(CssProperties.background_blend_mode)
    {
    }

    public Declaration SetValue(BackgroundBlendModeValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
