using System.Globalization;
using Sabk.Css.Base;
using Sabk.Css.Base.Enums;

namespace Sabk.Css.Values.Types;

public class NumeralLengthValue : ValueBase
{
    public double NumeralValue { get; protected set; }
    public LengthUnits Unit { get; protected set; }

    public NumeralLengthValue(double value, LengthUnits unit)
    {
        NumeralValue = value;
        Unit = unit;
    }

    public NumeralLengthValue(float value, LengthUnits unit)
    {
        NumeralValue = value;
        Unit = unit;
    }

    public NumeralLengthValue(int value, LengthUnits unit)
    {
        NumeralValue = value;
        Unit = unit;
    }

    public override string Value()
    {
        return $"{Math.Round(NumeralValue, 2).ToString(CultureInfo.InvariantCulture)}{Unit}";
    }

    public static NumeralLengthValue Point(int value)
    {
        return new NumeralLengthValue(value, LengthUnits.pt);
    }

    public static NumeralLengthValue Point(float value)
    {
        return new NumeralLengthValue(value, LengthUnits.pt);
    }

    public static NumeralLengthValue Point(double value)
    {
        return new NumeralLengthValue(value, LengthUnits.pt);
    }

    public static NumeralLengthValue Pixel(int value)
    {
        return new NumeralLengthValue(value, LengthUnits.px);
    }

    public static NumeralLengthValue Pixel(float value)
    {
        return new NumeralLengthValue(value, LengthUnits.px);
    }

    public static NumeralLengthValue Em(double value)
    {
        return new NumeralLengthValue(value, LengthUnits.em);
    }

    public static NumeralLengthValue Rem(double value)
    {
        return new NumeralLengthValue(value, LengthUnits.rem);
    }

    public static NumeralLengthValue Ch(double value)
    {
        return new NumeralLengthValue(value, LengthUnits.ch);
    }

    public static NumeralLengthValue Vw(double value)
    {
        return new NumeralLengthValue(value, LengthUnits.vw);
    }

    public static NumeralLengthValue Vh(double value)
    {
        return new NumeralLengthValue(value, LengthUnits.vh);
    }

    public static NumeralLengthValue Vmin(double value)
    {
        return new NumeralLengthValue(value, LengthUnits.vmin);
    }

    public static NumeralLengthValue Vmax(double value)
    {
        return new NumeralLengthValue(value, LengthUnits.vmax);
    }
}
