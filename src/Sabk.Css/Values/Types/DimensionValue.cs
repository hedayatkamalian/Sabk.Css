using System.Globalization;
using Sabk.Css.Base;

namespace Sabk.Css.Values.Types;

public class DimensionValue<TUnit> : ValueBase where TUnit : Enum
{
    public double Number { get; protected set; }
    public TUnit Unit { get; protected set; }

    public DimensionValue(double number, TUnit unit)
    {
        Number = number;
        Unit = unit;
    }

    public override string Value()
    {
        return $"{Math.Round(Number, 2).ToString(CultureInfo.InvariantCulture)}{Unit}";
    }
}
