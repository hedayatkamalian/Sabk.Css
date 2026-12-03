using Sabk.Css.Base.Enums;

namespace Sabk.Css.Values.Types;

public class AngleValue : DimensionValue<AngleUnits>
{
    public AngleValue(double number, AngleUnits unit) : base(number, unit)
    {
    }

    public static AngleValue Deg(double value)
    {
        return new AngleValue(value, AngleUnits.deg);
    }

    public static AngleValue Rad(double value)
    {
        return new AngleValue(value, AngleUnits.rad);
    }

    public static AngleValue Grad(double value)
    {
        return new AngleValue(value, AngleUnits.grad);
    }

    public static AngleValue Turn(double value)
    {
        return new AngleValue(value, AngleUnits.turn);
    }
}
