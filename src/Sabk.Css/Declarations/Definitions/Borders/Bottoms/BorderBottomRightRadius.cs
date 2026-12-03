using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.Borders.All;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Borders.Bottoms;

public class BorderBottomRightRadius : BorderXRadius,
    AcceptFirstOrBoth<NumeralLengthValue, NumeralLengthValue>,
    AcceptFirstOrBoth<PercentValue, PercentValue>
{
    public BorderBottomRightRadius() : base(CssProperties.border_bottom_right_radius)
    {
    }

}
