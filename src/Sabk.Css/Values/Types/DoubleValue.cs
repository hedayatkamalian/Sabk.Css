using Sabk.Css.Base;

namespace Sabk.Css.Values.Types;

public class DoubleValue : ValueBase
{
    private ValueBase _firstValue;
    private ValueBase _secondValue;

    public DoubleValue(ValueBase firstValue, ValueBase secondValue)
    {
        _firstValue = firstValue;
        _secondValue = secondValue;
    }

    public override string Value()
    {
        return $"{_firstValue.Value()} {_secondValue.Value()}";
    }
}
