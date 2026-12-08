using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class Order : Declaration, Accept<int>, Accept<MathValue>
{
    public Order() : base(CssProperties.order) { }

    public Declaration SetValue(int value)
    {
        return SetValueBase(new NumeralValue(value));
    }

    public Declaration SetValue(MathValue value)
    {
        return SetValueBase(value ?? throw new ArgumentNullException(nameof(value)));
    }
}
