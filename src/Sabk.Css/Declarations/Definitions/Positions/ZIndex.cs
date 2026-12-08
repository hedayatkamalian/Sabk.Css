using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Positions;

public class ZIndex : Declaration, Accept<NumeralValue>
{
    public ZIndex() : base(Base.Enums.CssProperties.z_index) { }
    public Declaration SetValue(NumeralValue value)
    {
        return SetValueBase(value);
    }
}
