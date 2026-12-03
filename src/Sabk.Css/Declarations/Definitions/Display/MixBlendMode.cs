using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Displays;

namespace Sabk.Css.Declarations.Definitions.Display;

public class MixBlendMode : Declaration, Accept<MixBlendModeValues>
{
    public MixBlendMode() : base(Base.Enums.CssProperties.mix_blend_mode) { }
    public Declaration SetValue(MixBlendModeValues value)
    {
        return SetValueBase(value.ToString());
    }
}
