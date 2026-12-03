using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Shorthands.Borders;

public class BorderRadius : ShortHandBase
{
    private List<ValueBase> radiusValues = new List<ValueBase>();

    public BorderRadius() : base(CssProperties.border_radius)
    {
    }

    public BorderRadius Set(NumeralLengthValue value)
    {
        return Set(new ValueBase[] { value });
    }

    public BorderRadius Set(PercentValue value)
    {
        return Set(new ValueBase[] { value });

    }

    public BorderRadius Set(NumeralLengthValue topLeft, NumeralLengthValue topRight)
    {
        return Set(new ValueBase[] { topLeft, topRight });
    }

    public BorderRadius Set(PercentValue topLeft, PercentValue topRight)
    {
        return Set(new ValueBase[] { topRight, topRight });
    }

    public BorderRadius Set(NumeralLengthValue topLeft, NumeralLengthValue topRight, NumeralLengthValue bottomRight)
    {
        return Set(new ValueBase[] { topLeft, topRight, bottomRight });

    }

    public BorderRadius Set(PercentValue topLeft, PercentValue topRight, PercentValue bottomRight)
    {
        return Set(new ValueBase[] { topLeft, topRight, bottomRight });

    }

    public BorderRadius Set(NumeralLengthValue topLeft, NumeralLengthValue topRight, NumeralLengthValue bottomRight, NumeralLengthValue bottomLeft)
    {
        return Set(new ValueBase[] { topLeft, topRight, bottomRight, bottomLeft });

    }

    public BorderRadius Set(PercentValue topLeft, PercentValue topRight, PercentValue bottomRight, PercentValue bottomLeft)
    {
        return Set(new ValueBase[] { topLeft, topRight, bottomRight, bottomLeft });

    }

    private BorderRadius Set(IEnumerable<ValueBase> values)
    {
        ClearOverride();
        radiusValues.Clear();
        radiusValues.AddRange(values);
        return this;

    }

    private SimpleValue MakeValue()
    {
        return new SimpleValue(JoinValues(radiusValues.Select(p => p.Value()).ToArray()));
    }

    public override string ToString()
    {
        Value = OverrideValue ?? MakeValue();
        return base.ToString();
    }
}
