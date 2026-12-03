using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Shorthands;

public class FourDirectionShortHand : ShortHandBase
{
    private List<ValueBase> _directionValues = new List<ValueBase>();

    public FourDirectionShortHand(CssProperties propertyName) : base(propertyName)
    {
    }

    public FourDirectionShortHand SetValue(NumeralLengthValue value)
    {
        return SetValue(new ValueBase[] { value });
    }

    public FourDirectionShortHand SetValue(PercentValue value)
    {
        return SetValue(new ValueBase[] { value });

    }

    public FourDirectionShortHand SetValue(NumeralLengthValue topBottom, NumeralLengthValue leftRight)
    {
        return SetValue(new ValueBase[] { topBottom, leftRight });
    }

    public FourDirectionShortHand SetValue(PercentValue topBottom, PercentValue leftRight)
    {
        return SetValue(new ValueBase[] { topBottom, leftRight });
    }

    public FourDirectionShortHand SetValue(NumeralLengthValue top, NumeralLengthValue leftRight, NumeralLengthValue bottom)
    {
        return SetValue(new ValueBase[] { top, leftRight, bottom });

    }

    public FourDirectionShortHand SetValue(PercentValue top, PercentValue leftRight, PercentValue bottom)
    {
        return SetValue(new ValueBase[] { top, leftRight, bottom });

    }

    public FourDirectionShortHand SetValue(NumeralLengthValue top, NumeralLengthValue right, NumeralLengthValue bottom, NumeralLengthValue left)
    {
        return SetValue(new ValueBase[] { top, right, bottom, left });

    }

    public FourDirectionShortHand SetValue(PercentValue top, PercentValue right, PercentValue bottom, PercentValue left)
    {
        return SetValue(new ValueBase[] { top, right, bottom, left });

    }

    private FourDirectionShortHand SetValue(IEnumerable<ValueBase> values)
    {
        ClearOverride();
        _directionValues.Clear();
        _directionValues.AddRange(values);
        return this;

    }

    private SimpleValue MakeValue()
    {
        return new SimpleValue(JoinValues(_directionValues.Select(p => p.Value()).ToArray()));
    }

    public override string ToString()
    {
        Value = OverrideValue ?? MakeValue();
        return base.ToString();
    }
}
