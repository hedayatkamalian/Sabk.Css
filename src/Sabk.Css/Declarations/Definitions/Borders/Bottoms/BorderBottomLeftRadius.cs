using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.Borders.All;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Borders.Bottoms;

public class BorderBottomLeftRadius : BorderXRadius,
    AcceptFirstOrBoth<NumeralLengthValue, NumeralLengthValue>,
    AcceptFirstOrBoth<PercentValue, PercentValue>
{
    public BorderBottomLeftRadius() : base(CssProperties.border_bottom_left_radius)
    {
    }
}
