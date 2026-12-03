using System.Globalization;
using Sabk.Css.Base;

namespace Sabk.Css.Values.Types;

public class FlexValue : ValueBase
{
    public double Number { get; protected set; }

    public FlexValue(double number)
    {
        Number = number;
    }

    public override string Value()
    {
        return $"{Math.Round(Number, 2).ToString(CultureInfo.InvariantCulture)}fr";
    }

    public static FlexValue Fr(double value)
    {
        return new FlexValue(value);
    }
}
