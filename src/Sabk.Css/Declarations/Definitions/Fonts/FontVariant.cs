using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Fonts;

public class FontVariant : Declaration
{
    public FontVariant() : base(CssProperties.font_variant)
    {
    }

    public Declaration SetSmallCaps()
    {
        Value = new SimpleValue("small-caps");
        return this;
    }
}
