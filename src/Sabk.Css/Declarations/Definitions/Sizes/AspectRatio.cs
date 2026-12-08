using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Sizes;

public class AspectRatio : Declaration, AcceptFirstOrBoth<NumeralValue, NumeralValue>
{
    public AspectRatio() : base(CssProperties.aspect_ratio) { }

    public Declaration SetValue(NumeralValue ratio)
    {
        return SetValueBase(DeclarationValues.Positive(ratio, nameof(ratio)));
    }

    public Declaration SetValue(NumeralValue width, NumeralValue height)
    {
        return SetValueBase(new SimpleValue(Ratio(width, height)));
    }

    public Declaration SetAuto()
    {
        return SetValueBase(new SimpleValue("auto"));
    }

    public Declaration SetAuto(NumeralValue width, NumeralValue height)
    {
        return SetValueBase(new SimpleValue($"auto {Ratio(width, height)}"));
    }

    private static string Ratio(NumeralValue width, NumeralValue height)
    {
        return $"{DeclarationValues.Positive(width, nameof(width)).Value()} / {DeclarationValues.Positive(height, nameof(height)).Value()}";
    }
}
