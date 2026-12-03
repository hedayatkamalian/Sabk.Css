using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Positions;

namespace Sabk.Css.Declarations.Definitions.Positions;

public class Position : Declaration, Accept<PositionValues>
{
    public Position() : base(CssProperties.position)
    {
    }

    public Declaration SetValue(PositionValues value)
    {
        return SetValueBase(value.ToString());
    }
}
