using System.Globalization;
using Sabk.Css.Base;

namespace Sabk.Css.Values.Types;

public class NumeralValue : ValueBase
{
    public double Val { get; protected set; }

    public NumeralValue(double value)
    {
        Val = value;
    }

    public NumeralValue(float value)
    {
        Val = value;
    }

    public NumeralValue(int value)
    {
        Val = value;
    }

    public static NumeralValue Make (double value)
    {
        return new NumeralValue(value);
    }

    public override string Value()
    {
        return Val.ToString(CultureInfo.InvariantCulture);
    }
}
