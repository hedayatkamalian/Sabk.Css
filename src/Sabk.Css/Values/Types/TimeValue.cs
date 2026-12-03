using Sabk.Css.Base.Enums;

namespace Sabk.Css.Values.Types;

public class TimeValue : DimensionValue<TimeUnits>
{
    public TimeValue(double number, TimeUnits unit) : base(number, unit)
    {
    }

    public static TimeValue Seconds(double value)
    {
        return new TimeValue(value, TimeUnits.s);
    }

    public static TimeValue Milliseconds(double value)
    {
        return new TimeValue(value, TimeUnits.ms);
    }
}
