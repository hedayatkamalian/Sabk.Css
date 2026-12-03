using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Backgrounds;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundOrigin : Declaration, Accept<BackgroundOriginValues>
{
    public BackgroundOrigin() : base(CssProperties.background_origin)
    {
    }

    public Declaration SetValue(BackgroundOriginValues value)
    {
        return SetValueBase(value.ToString());
    }
}
