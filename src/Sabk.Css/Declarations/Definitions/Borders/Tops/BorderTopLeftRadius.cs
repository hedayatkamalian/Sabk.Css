using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.Borders.All;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Borders.Tops;

public class BorderTopLeftRadius : BorderXRadius,
    AcceptFirstOrBoth<NumeralLengthValue, NumeralLengthValue>,
    AcceptFirstOrBoth<PercentValue, PercentValue>
{
    public BorderTopLeftRadius() : base(CssProperties.border_top_left_radius)
    {
    }
}
