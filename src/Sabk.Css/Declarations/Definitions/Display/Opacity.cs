using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Display;

public class Opacity : Declaration, Accept<NumeralValue>
{
    public Opacity() : base(Base.Enums.CssProperties.opacity) { }

    public Declaration SetValue(NumeralValue value)
    {
        return SetValueBase(value);
    }
}
