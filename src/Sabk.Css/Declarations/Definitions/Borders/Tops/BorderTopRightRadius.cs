using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.Borders.All;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Borders.Tops;

public class BorderTopRightRadius : BorderXRadius,
    AcceptFirstOrBoth<NumeralLengthValue, NumeralLengthValue>,
    AcceptFirstOrBoth<PercentValue, PercentValue>
{
    public BorderTopRightRadius() : base(CssProperties.border_top_right_radius)
    {
    }

}
