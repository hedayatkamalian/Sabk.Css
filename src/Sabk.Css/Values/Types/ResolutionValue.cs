using Sabk.Css.Base.Enums;

namespace Sabk.Css.Values.Types;

public class ResolutionValue : DimensionValue<ResolutionUnits>
{
    public ResolutionValue(double number, ResolutionUnits unit) : base(number, unit)
    {
    }

    public static ResolutionValue Dpi(double value)
    {
        return new ResolutionValue(value, ResolutionUnits.dpi);
    }

    public static ResolutionValue Dpcm(double value)
    {
        return new ResolutionValue(value, ResolutionUnits.dpcm);
    }

    public static ResolutionValue Dppx(double value)
    {
        return new ResolutionValue(value, ResolutionUnits.dppx);
    }

    public static ResolutionValue X(double value)
    {
        return new ResolutionValue(value, ResolutionUnits.x);
    }
}
